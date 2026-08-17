namespace Game.Editor
{
    using Game.Serialization;
    using UnityEditor;
    using UnityEngine;

    /// <summary>
    /// Draws a <see cref="SceneField"/> as a scene asset slot and keeps the stored scene name in
    /// sync with whatever is dropped into it.
    /// </summary>
    [CustomPropertyDrawer(typeof(SceneField))]
    public class SceneFieldPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, GUIContent.none, property);

            SerializedProperty sceneAsset = property.FindPropertyRelative("_sceneAsset");
            SerializedProperty sceneName = property.FindPropertyRelative("_sceneName");

            if (sceneAsset != null && sceneName != null)
            {
                position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

                sceneAsset.objectReferenceValue = EditorGUI.ObjectField(
                    position, sceneAsset.objectReferenceValue, typeof(SceneAsset), allowSceneObjects: false);

                sceneName.stringValue = sceneAsset.objectReferenceValue != null
                    ? sceneAsset.objectReferenceValue.name
                    : string.Empty;
            }
            else
            {
                EditorGUI.LabelField(position, label, new GUIContent("SceneField is missing its backing fields"));
            }

            EditorGUI.EndProperty();
        }
    }
}
