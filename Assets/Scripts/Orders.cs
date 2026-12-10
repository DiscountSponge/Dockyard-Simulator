using UnityEngine;
[System.Serializable]
public class Orders
{
    // each is a row in ship order, so only one line of a larger order
    public CargoType type;
    public string itemName;
    public bool filled;
 
}
