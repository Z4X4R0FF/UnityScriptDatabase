namespace Game.Serialization
{
    using System;
    using UnityEngine;
    using UnityEngine.Serialization;

    /// <summary>
    /// Inspector field that accepts a scene asset by drag and drop but stores its name, so scene
    /// loading survives renames and moves that a hard-coded string would not.
    /// </summary>
    /// <remarks>
    /// The drawer lives in the editor assembly; see <c>SceneFieldDrawer</c>.
    /// Based on https://answers.unity.com/questions/242794/inspector-field-for-scene-asset.html
    /// </remarks>
    [Serializable]
    public class SceneField
    {
        [FormerlySerializedAs("m_SceneAsset")]
        [SerializeField] private UnityEngine.Object _sceneAsset;

        [FormerlySerializedAs("m_SceneName")]
        [SerializeField] private string _sceneName = string.Empty;

        public string SceneName => _sceneName;

        public bool IsAssigned => !string.IsNullOrEmpty(_sceneName);

        /// <summary>Lets the field be passed straight to <c>SceneManager.LoadScene</c>.</summary>
        public static implicit operator string(SceneField sceneField) => sceneField.SceneName;

        public override string ToString() => _sceneName;
    }
}
