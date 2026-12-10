using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform crane;
    public Vector3 offset = new Vector3(0f, 35f, -55f);
    public float lookAtHeight = 12f;
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (crane == null) return;

        
        Vector3 desiredPos = crane.position + (crane.rotation * offset);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(crane.position + Vector3.up * lookAtHeight);
    }
}