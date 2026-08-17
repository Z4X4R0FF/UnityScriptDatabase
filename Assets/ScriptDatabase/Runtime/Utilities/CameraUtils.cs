namespace Game.Utilities
{
    using UnityEngine;

    public static class CameraUtils
    {
        /// <summary>
        /// World-space size of an orthographic camera's viewport. Meaningless for a perspective
        /// camera, where the visible size depends on distance.
        /// </summary>
        public static Vector2 ViewSize(this Camera camera) =>
            camera.orthographicSize * 2f * new Vector2(camera.aspect, 1f);

        /// <inheritdoc cref="ViewSize"/>
        public static Vector2 HalfViewSize(this Camera camera) => camera.ViewSize() / 2f;

        /// <summary><see cref="ViewSize"/> of <see cref="Camera.main"/>, or zero if there is none.</summary>
        public static Vector2 MainViewSize()
        {
            Camera camera = Camera.main;

            return camera != null ? camera.ViewSize() : Vector2.zero;
        }

        /// <inheritdoc cref="MainViewSize"/>
        public static Vector2 MainHalfViewSize() => MainViewSize() / 2f;
    }
}
