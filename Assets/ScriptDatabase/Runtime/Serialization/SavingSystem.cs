namespace Game.Serialization
{
    using System;
    using System.IO;
    using System.Reflection;
    using System.Runtime.Serialization;
    using System.Runtime.Serialization.Formatters.Binary;
    using System.Threading.Tasks;
    using JetBrains.Annotations;
    using UnityEngine;

    /// <summary>
    /// Binary save/load on top of <see cref="Application.persistentDataPath"/>.
    /// Writes go through a temporary file and are then moved into place, so a crash mid-save
    /// leaves the previous save intact instead of a truncated one.
    /// </summary>
    /// <remarks>
    /// Serialization uses <see cref="BinaryFormatter"/>: convenient for whole object graphs, but
    /// it executes type resolution while reading, so it must only ever be pointed at files the
    /// game itself wrote. For anything that crosses a trust boundary (cloud saves, user imports)
    /// use JSON or a hand-written reader instead.
    /// </remarks>
    public static class SavingSystem
    {
        private const string FileExtension = ".dat";
        private const string TempExtension = ".tmp";

        public static string MakePersistentFilePath(string path) =>
            Path.Combine(Application.persistentDataPath, path + FileExtension);

        #region File IO

        public static byte[] LoadFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File {filePath} does not exist", filePath);

            return File.ReadAllBytes(filePath);
        }

        public static void SaveFile(string filePath, byte[] data)
        {
            string tempPath = PrepareWrite(filePath);

            File.WriteAllBytes(tempPath, data);
            CommitWrite(tempPath, filePath);
        }

        public static async Task SaveFileAsync(string filePath, byte[] data)
        {
            string tempPath = PrepareWrite(filePath);

            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None,
                       bufferSize: 4096, useAsync: true))
            {
                await stream.WriteAsync(data, 0, data.Length);
            }

            CommitWrite(tempPath, filePath);
        }

        private static string PrepareWrite(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);

            if (string.IsNullOrEmpty(directory))
                throw new ArgumentException($"Can't get directory from {filePath}", nameof(filePath));

            Directory.CreateDirectory(directory);

            return filePath + TempExtension;
        }

        private static void CommitWrite(string tempPath, string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);

            File.Move(tempPath, filePath);
        }

        #endregion

        #region Serialization

        public static byte[] SerializeToBytes(object obj)
        {
            using var stream = new MemoryStream();

            try
            {
                new BinaryFormatter().Serialize(stream, obj);
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
                return null;
            }

            return stream.ToArray();
        }

        public static Task<byte[]> SerializeToBytesAsync(object obj) => Task.Run(() => SerializeToBytes(obj));

        /// <returns>The deserialized value, or <paramref name="fallback"/> if the data cannot be read.</returns>
        /// <param name="searchAllAssemblies">
        /// Resolves saved type names against every loaded assembly. Needed when types were moved
        /// between assemblies since the save was written — for example after introducing an asmdef.
        /// </param>
        [CanBeNull]
        public static T Deserialize<T>(byte[] data, bool searchAllAssemblies = true, T fallback = default)
        {
            using var stream = new MemoryStream(data, writable: false);

            var formatter = new BinaryFormatter();

            if (searchAllAssemblies)
                formatter.Binder = new FromAllAssembliesDeserializationBinder();

            try
            {
                return (T)formatter.Deserialize(stream);
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
                return fallback;
            }
        }

        /// <summary>Copies an object graph by round-tripping it through the serializer.</summary>
        /// <remarks>https://stackoverflow.com/questions/129389/how-do-you-do-a-deep-copy-of-an-object-in-net</remarks>
        public static T DeepClone<T>(this T obj)
        {
            byte[] bytes = SerializeToBytes(obj);

            return bytes == null ? default : Deserialize<T>(bytes);
        }

        #endregion

        #region Serialize and save

        /// <returns><c>true</c> when the object was serialized and written to disk.</returns>
        public static bool SerializeAndSave(object obj, string filePath)
        {
            byte[] bytes = SerializeToBytes(obj);

            if (bytes == null)
            {
                Debug.LogError($"Serialization failed, nothing written to {filePath}.");
                return false;
            }

            try
            {
                SaveFile(filePath, bytes);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Error saving {filePath}: {e.Message}");
                return false;
            }
        }

        /// <inheritdoc cref="SerializeAndSave"/>
        public static async Task<bool> SerializeAndSaveAsync(object obj, string filePath)
        {
            byte[] bytes = await SerializeToBytesAsync(obj);

            if (bytes == null)
            {
                Debug.LogError($"Serialization failed, nothing written to {filePath}.");
                return false;
            }

            try
            {
                await SaveFileAsync(filePath, bytes);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Error saving {filePath}: {e.Message}");
                return false;
            }
        }

        #endregion

        /// <summary>
        /// Resolves a saved type name against every loaded assembly instead of only the one it was
        /// written from, so moving a type to another assembly does not invalidate existing saves.
        /// </summary>
        private sealed class FromAllAssembliesDeserializationBinder : SerializationBinder
        {
            public override Type BindToType(string assemblyName, string typeName)
            {
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type type = Type.GetType($"{typeName}, {assembly.FullName}");

                    if (type != null)
                        return type;
                }

                return Type.GetType($"{typeName}, {Assembly.GetExecutingAssembly().FullName}");
            }
        }
    }
}
