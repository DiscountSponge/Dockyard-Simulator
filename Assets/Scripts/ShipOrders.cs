using System.Collections.Generic;
using UnityEngine;

public class ShipOrders : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<Orders> orders = new List<Orders> ();
    public Items item;
    public int orderCount;
    void Start()
    {
        orderCount = Random.Range(1, 6);
     
        makeOrder(orderCount);
    }

    // Update is called once per frame
    void makeOrder(int count)
    {
        orders = new List<Orders>();
        for (int i = 0; i < count; i++) // gets each item then adds it to the ORDER
        {
            Orders currentOrder = new Orders();

            currentOrder.type = (CargoType)Random.Range(0, 4); //Gets 1 of the 3 
            currentOrder.itemName = item.getRandomItem(currentOrder.type); //Gets a random item of that type
            currentOrder.filled = false; //Sets the order to unfilled
            Debug.Log(currentOrder.type + " " + currentOrder.itemName + " " + currentOrder.filled);
            orders.Add(currentOrder);
        }
    }

    public bool checkOrder(CargoItem cargo)
    {
        foreach (Orders order in orders)
        {
            if (order.type == cargo.cargoType && !order.filled) //order not filled here ensures that if there are multiple orders of the same type, it will only fill the first one that is unfilled
            {
                order.filled = true;
                Debug.Log("Order filled: " + order.type + " " + order.itemName);
                return true;
            }
        }
        Debug.Log("No matching order found for: " + cargo.cargoType + " " + cargo.name);
        return false;
    }
}
