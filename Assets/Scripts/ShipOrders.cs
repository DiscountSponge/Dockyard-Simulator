using System.Collections.Generic;
using UnityEngine;
using System.Text; 
using TMPro;

public class ShipOrders : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<Orders> orders = new List<Orders>();
    public TMP_Text orderText;
    public int orderCount;
    void Start()
    {

        Items item = FindFirstObjectByType<Items>();


        if (item == null)
        {
            Debug.LogError("Could not find the Items script anywhere in the scene!");// would not let me drag and drop the script into the inspector for some reason, so I had to find it in the scene
            return;
        }
        orderCount = Random.Range(1, 6);

        MakeOrder(orderCount, item);


    }

    // Update is called once per frame
    void MakeOrder(int count, Items item)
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
        UpdateOrderDisplay();
    }

    public bool CheckOrder(CargoItem cargo)
    {
        foreach (Orders order in orders)
        {
            if (order.type == cargo.cargoType && !order.filled) //order not filled here ensures that if there are multiple orders of the same type, it will only fill the first one that is unfilled
            {
                order.filled = true;
                UpdateOrderDisplay();
                Debug.Log("Order filled: " + order.type + " " + order.itemName);
                return true;
            }
        }
        Debug.Log("No matching order found for: " + cargo.cargoType + " " + cargo.name);
        return false;
    }

    //Updating UI over ship[

    private void UpdateOrderDisplay()
    {
        if (orderText == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>SHIP MANIFEST</b>\n"); // Title

        foreach (Orders order in orders)
        {

            string colorHex = "white";
            // Pick color based on CargoType
            switch (order.type)
            {
                case CargoType.Food: colorHex = "#00FF00"; break; // White
                case CargoType.General: colorHex = "#0000FF"; break; // Blue
                case CargoType.Machinery: colorHex = "#FF0000"; break; // Red
                case CargoType.Electronics: colorHex = "#A9A9A9"; break; // Black
            }

            string line = $"{order.itemName}";

            // If filled, add strike-through tags <s> and dim the color
            if (order.filled)
            {
                sb.AppendLine($"<color={colorHex}><s>{line}</s></color>");
            }
            else
            {
                sb.AppendLine($"<color={colorHex}>{line}</color>");
            }
        }

        // Apply the new text
        orderText.SetText(sb.ToString());
    }
}
        