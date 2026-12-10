using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform crane;
    public Vector3 offset = new Vector3(0f, 35f, -55f);
    public float lookAtHeight = 12f;
    public float smoothSpeed = 8f;

    [Header("Optional Mouse Wheel Zoom")]
    public float zoomSpeed = 10f;
    public float minZoom = 0.5f;
    public float maxZoom = 2.0f;
    private float zoomFactor = 1f;

    void LateUpdate()
    {
        if (crane == null) return;

        // Scroll wheel lets you pull back or zoom in live during Play Mode
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            zoomFactor = Mathf.Clamp(zoomFactor - scroll * zoomSpeed * Time.deltaTime * 10f, minZoom, maxZoom);
        }

        Vector3 desiredPos = crane.position + crane.rotation * (offset * zoomFactor);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(crane.position + Vector3.up * lookAtHeight);
    }
}