using UnityEngine;

public class SlotScript : MonoBehaviour
{
    public bool isOccupied = false;
   

    // When something falls into the slot's trigger box
    void OnTriggerEnter(Collider other)
    {
        // If the slot is already full, ignore it
        if (isOccupied) return;

        // checks if crate is in the trigger box, if it is then snap it to the slot and mark it as delivered
        if (other.gameObject.transform.parent == null) {
            if (other.CompareTag("Crate"))
            {
                SnapCrate(other.gameObject);
            }
        }
       
    }

    void SnapCrate(GameObject crate)
    {
        isOccupied = true;
        Debug.Log("Crate caught by slot");

        // stop physics so it doesnt move about and snap to the slot
        if (crate.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        
        
        if (crate.TryGetComponent<CargoItem>(out CargoItem cargoItem))
        {
            ShipOrders ship = GetComponentInParent<ShipOrders>();

            if (ship != null)
            {
                bool orderFilled = ship.CheckOrder(cargoItem);
                if (!orderFilled)
                {
                    GameState.Instance.RemoveScore(10);

                    Debug.Log("No matching order found for: " + cargoItem.cargoType + " " + cargoItem.name);
                }
            }

            // Mark as delivered
            cargoItem.isDelivered = true;
            if (GameState.Instance != null)
            {
                GameState.Instance.AddScore(10);
            }
        }

       
        crate.transform.localScale = new Vector3(0.373f, 0.56f, 0.373f);
        crate.transform.position = transform.position + Vector3.up * 0.5f;
        crate.transform.rotation = Quaternion.Euler(0f, -90f, 0f); // Reset rotation to avoid weird angles when dropping. Will be strasight when dropped
        // Just give it back to the physics engine and let it fall
        crate.transform.SetParent(transform);

      

        // Change layer so the crane can't pick it up again
        crate.layer = LayerMask.NameToLayer("Delivered");
    }

}