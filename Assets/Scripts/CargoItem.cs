using UnityEngine;

public enum CargoType
{
    Food,
    General,
    Machinery,
    Electronics
}

public class CargoItem : MonoBehaviour
{
    public CargoType cargoType;
    [HideInInspector] public bool isDelivered = false;
}

