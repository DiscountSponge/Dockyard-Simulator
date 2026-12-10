using UnityEngine;

public class SpreaderController : MonoBehaviour
{
    public Transform grabber;
    private GameObject crate;
    public float rayDistance = 7f;
    public AudioSource audioSource;
    public AudioClip grabSound;
    LayerMask layerMask;

    //code from unity docs
    void Awake()
    {
        layerMask = LayerMask.GetMask("Crate");
    }

    void Update()
    {
        //check if a crate is in range and if the player presses the grab button
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (crate == null) TryPickUp();
            else DropCrate();
        }
    }

    //Make sure a crate is there to pick up, and call the pickUpCrate function
    void TryPickUp()
    {
        if (Physics.Raycast(grabber.position, Vector3.down, out RaycastHit hit, rayDistance, layerMask))
        {
            crate = hit.collider.gameObject;
            PickUpCrate(crate);
        }
    }

    void PickUpCrate(GameObject target)
    {
        if (target.TryGetComponent<Rigidbody>(out Rigidbody rb))
        { // Modern way of checking for a component
            rb.isKinematic = true;
        }
        audioSource.PlayOneShot(grabSound);
        target.transform.SetParent(grabber);
        target.transform.localPosition = Vector3.zero;
    }

    void DropCrate()
    {
        crate.transform.SetParent(null);
        
        if (crate.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        crate = null;
    }
}