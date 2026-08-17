namespace Game.UI
{
    using UnityEngine;

    /// <summary>
    /// Grows a bottom-anchored panel upwards by the height of the bottom safe area inset, so a
    /// background stays flush with the screen edge while its content clears the gesture bar.
    /// Use this instead of <see cref="SafeArea"/> when the panel should still bleed to the edge.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class SafeBottomPanel : MonoBehaviour
    {
        private void Start()
        {
            var canvas = GetComponentInParent<Canvas>();

            if (canvas == null)
            {
                Debug.LogError($"{name} is not inside a Canvas, cannot compensate the safe area", this);
                return;
            }

            var canvasRect = (RectTransform)canvas.transform;
            var panel = (RectTransform)transform;

            float inset = canvasRect.sizeDelta.y * Screen.safeArea.yMin / Screen.height;

            panel.sizeDelta += inset * Vector2.up;
        }
    }
}
