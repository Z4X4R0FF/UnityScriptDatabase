namespace Game.Extensions
{
    using UnityEngine;

    /// <summary>
    /// Converts viewport, screen or world positions into canvas space, so a UI element can be
    /// anchored to something that lives in the 3D scene. Screen space canvases only.
    /// </summary>
    /// <example>
    /// <code>
    /// marker.anchoredPosition = canvas.WorldToCanvasPosition(target.position);
    /// </code>
    /// </example>
    /// <remarks>https://gist.github.com/FlaShG/ac3afac0ef65d98411401f2b4d8a43a5</remarks>
    public static class CanvasPositioningExtensions
    {
        public static Vector3 WorldToCanvasPosition(this Canvas canvas, Vector3 worldPosition, Camera camera = null)
        {
            camera = camera != null ? camera : Camera.main;

            if (camera == null)
            {
                Debug.LogError("No camera to project from: pass one explicitly or tag a camera as MainCamera.");
                return Vector3.zero;
            }

            return canvas.ViewportToCanvasPosition(camera.WorldToViewportPoint(worldPosition));
        }

        public static Vector3 ScreenToCanvasPosition(this Canvas canvas, Vector3 screenPosition)
        {
            var viewportPosition = new Vector3(
                screenPosition.x / Screen.width,
                screenPosition.y / Screen.height,
                0f
            );

            return canvas.ViewportToCanvasPosition(viewportPosition);
        }

        public static Vector3 ViewportToCanvasPosition(this Canvas canvas, Vector3 viewportPosition)
        {
            Vector3 centered = viewportPosition - new Vector3(0.5f, 0.5f, 0f);
            Vector2 canvasSize = ((RectTransform)canvas.transform).sizeDelta;

            return Vector3.Scale(centered, canvasSize);
        }
    }
}
