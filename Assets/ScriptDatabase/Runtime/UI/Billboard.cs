namespace Game.UI
{
    using UnityEngine;

    /// <summary>
    /// Keeps the object facing the camera plane. Aligns with the camera's forward rather than
    /// looking at its position, so a row of billboards stays parallel instead of fanning out.
    /// </summary>
    [ExecuteInEditMode]
    public class Billboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
                return;

            Transform cameraTransform = mainCamera.transform;

            transform.LookAt(transform.position + cameraTransform.forward, cameraTransform.up);
        }
    }
}
