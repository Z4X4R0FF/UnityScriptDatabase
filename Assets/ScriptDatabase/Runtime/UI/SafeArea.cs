namespace Game.UI
{
    using UnityEngine;

    /// <summary>
    /// Anchors a full-screen <see cref="RectTransform"/> to the device safe area, keeping content
    /// clear of notches, punch holes and gesture bars.
    /// </summary>
    /// <remarks>
    /// Re-applies when the safe area changes, so rotation and split-screen resizes are handled
    /// without the panel getting stuck at the launch orientation.
    /// </remarks>
    [RequireComponent(typeof(RectTransform))]
    public class SafeArea : MonoBehaviour
    {
        private RectTransform _panel;
        private Rect _appliedSafeArea;
        private Vector2Int _appliedScreenSize;

        private void Awake()
        {
            _panel = GetComponent<RectTransform>();

            if (_panel == null)
            {
                Debug.LogError($"Cannot apply safe area — no RectTransform on {name}", this);
                enabled = false;
            }
        }

        private void OnEnable() => Apply();

        private void Update()
        {
            if (Screen.safeArea != _appliedSafeArea || CurrentScreenSize() != _appliedScreenSize)
                Apply();
        }

        private void Apply()
        {
            Rect safeArea = Screen.safeArea;
            Vector2Int screenSize = CurrentScreenSize();

            if (screenSize.x == 0 || screenSize.y == 0)
                return;

            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;

            anchorMin.x /= screenSize.x;
            anchorMin.y /= screenSize.y;
            anchorMax.x /= screenSize.x;
            anchorMax.y /= screenSize.y;

            _panel.anchorMin = anchorMin;
            _panel.anchorMax = anchorMax;

            _appliedSafeArea = safeArea;
            _appliedScreenSize = screenSize;
        }

        private static Vector2Int CurrentScreenSize() => new Vector2Int(Screen.width, Screen.height);
    }
}
