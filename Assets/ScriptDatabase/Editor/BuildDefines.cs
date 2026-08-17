namespace Game.Editor
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEditor;
    using UnityEditor.Build;

    /// <summary>
    /// Reads and writes scripting define symbols through the <see cref="NamedBuildTarget"/> API,
    /// keeping the obsolete <see cref="BuildTargetGroup"/> overloads out of the rest of the code.
    /// </summary>
    public static class BuildDefines
    {
        public const string DebugSymbol = "DEBUG_BUILD";
        public const string ReleaseSymbol = "RELEASE_BUILD";

        public static NamedBuildTarget Selected => FromGroup(EditorUserBuildSettings.selectedBuildTargetGroup);

        public static NamedBuildTarget FromGroup(BuildTargetGroup group)
        {
            if (group == BuildTargetGroup.Unknown)
                throw new ArgumentException("Unknown build target group", nameof(group));

            return NamedBuildTarget.FromBuildTargetGroup(group);
        }

        public static IReadOnlyList<string> Get(NamedBuildTarget target)
        {
            PlayerSettings.GetScriptingDefineSymbols(target, out string[] defines);

            return defines;
        }

        public static bool Contains(NamedBuildTarget target, string symbol) => Get(target).Contains(symbol);

        /// <summary>
        /// Adds <paramref name="symbol"/> and removes <paramref name="opposite"/> in one write.
        /// </summary>
        /// <returns><c>true</c> when the stored defines actually changed.</returns>
        public static bool SetExclusive(NamedBuildTarget target, string symbol, string opposite)
        {
            List<string> defines = Get(target).ToList();

            bool changed = defines.Remove(opposite);

            if (!defines.Contains(symbol))
            {
                defines.Add(symbol);
                changed = true;
            }

            if (changed)
                PlayerSettings.SetScriptingDefineSymbols(target, defines.ToArray());

            return changed;
        }
    }
}
