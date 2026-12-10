using UnityEngine;

public class Items : MonoBehaviour
{
    public string[] food;
    public string[] machinery;
    public string[] electronics;
    public string[] general;


    void Awake() //had problem,s when it was in Start() so moved it to Awake() to ensure it runs before other scripts
    {
        // 50 Food Items
        food = new string[] {
        "Apple", "Banana", "Bread", "Cheese", "Chicken", "Eggs", "Fish", "Milk", "Rice", "Tomato",
        "Wheat Grain", "Frozen Beef", "Canned Beans", "Palm Oil", "Coffee Beans", "Powdered Milk", "Raw Sugar", "Tea Leaves", "Orange Juice Concentrate", "Livestock Feed",
        "Wine Bottles", "Chocolate Bars", "Flour Sacks", "Soybeans", "Potatoes", "Frozen Fish", "Cooking Oil", "Mineral Water", "Corn Kernels", "Barley",
        "Oats", "Salt Bags", "Black Pepper", "Cinnamon Sticks", "Honey Jars", "Peanut Butter", "Canned Tuna", "Tomato Paste", "Dried Lentils", "Pork (Frozen)",
        "Cheese Wheels", "Butter Blocks", "Yogurt (Chilled)", "Fresh Oranges", "Grapes", "Lemons", "Pineapples", "Almonds", "Walnuts", "Maple Syrup"
    };

        // 50 Machinery Items
        machinery = new string[] {
        "Hammer", "Screwdriver", "Wrench", "Drill", "Saw", "Grinder", "Bolt", "Nut", "Screw", "Fastener",
        "Diesel Engines", "Turbine Rotors", "Hydraulic Cylinders", "Gearbox Assemblies", "Heavy-Duty Axles", "Industrial Pumps", "Air Compressors", "Conveyor Belts", "Steel I-Beams", "Ship Propellers",
        "Anchor Chains", "Marine Winches", "Bulldozer Tracks", "Excavator Buckets", "Crane Cables", "Pneumatic Drills", "Welding Generators", "Tractor Transmissions", "Brake Drums", "Locomotive Wheels",
        "Forklift Masts", "Ball Bearings", "Drive Shafts", "Radiators", "Exhaust Manifolds", "Wind Turbine Gears", "Industrial Fans", "Boiler Tubes", "Valve Manifolds", "Pistons & Rings",
        "Foundry Molds", "Metal Castings", "Aluminum Extrusions", "Copper Tubing", "Drill Bits", "Saw Blades", "Motors (Electric)", "Motors (Diesel)", "Suspension Springs", "Clutch Plates"
    };

        // 50 Electronics Items
        electronics = new string[] {
        "Battery", "Cable", "Capacitor", "Resistor", "Inductor", "Transistor", "Integrated Circuit", "Microprocessor", "Memory Chip", "Printed Circuit Board",
        "Flat-screen TVs", "Lithium Batteries", "Server Racks", "Smartphones", "LED Panels", "Copper Wiring", "Solar Panels", "Medical Monitors", "Audio Speakers", "Camera Modules",
        "Router Equipment", "Hard Drives", "Industrial Sensors", "Power Transformers", "Gaming Consoles", "Drone Components", "Fiber Optic Cables", "Smart Watches", "Laptops", "Desktop PCs",
        "Computer Mice", "Keyboards", "Printers", "Scanners", "Projectors", "Microphones", "Headphones", "Graphics Cards", "RAM Sticks", "Solid State Drives (SSDs)",
        "Motherboards", "Power Supplies", "Ethernet Switches", "Modems", "Satellite Dishes", "Radio Transmitters", "Antennas", "GPS Modules", "Touchscreens", "LED Bulbs"
    };

        // 50 General Items
        general = new string[] {
        "Clothing", "Toys", "Books", "Tools", "Cleaning Supplies", "Office Supplies", "Healthcare Items", "Beauty Products", "Food Items", "Beverages",
        "Plywood Sheets", "Cotton Fabric", "Office Desks", "Paper Rolls", "Plastic Pellets", "Glass Panes", "Rubber Tires", "Flat-pack Furniture", "Clothing Bundles", "Roofing Tiles",
        "Fertilizer", "Paint Cans", "Ceramic Tiles", "Cardboard Boxes", "Cement Bags", "Wooden Pallets", "Steel Rebars", "Leather Hides", "Sandbags", "Bricks",
        "Flooring Timber", "PVC Pipes", "Insulation Foam", "Wallpaper Rolls", "Carpet Rolls", "Mattresses", "Wooden Chairs", "Toilet Paper", "Paper Towels", "Laundry Detergent",
        "Shampoo Bottles", "Soap Bars", "Toothpaste", "Diapers", "Pet Food", "Garden Tools", "Shovels", "Wheelbarrows", "Rope Coils", "Duct Tape"
    };
    }

    public string getRandomItem(CargoType cargoType)
    {
        switch (cargoType)
        {
            case CargoType.Food:
                return food[Random.Range(0, food.Length)];
            case CargoType.Machinery:
                return machinery[Random.Range(0, machinery.Length)];
            case CargoType.Electronics:
                return electronics[Random.Range(0, electronics.Length)];
            case CargoType.General:
                return general[Random.Range(0, general.Length)];
            default:
                return "Unknown Item";
        }
    }
}
