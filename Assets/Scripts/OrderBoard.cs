using UnityEngine;

public class Script : MonoBehaviour
{
    private void LateUpdate()
    {//late update so that its not chasing the camera, its where the camera is at the end of frame
        if (Camera.main != null)
        {
            //Was mirrored before 
            transform.rotation = Camera.main.transform.rotation;
        }
    }
}
