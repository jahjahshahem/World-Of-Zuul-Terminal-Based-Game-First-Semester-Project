/* Space class for modeling spaces (rooms, caves, ...)
 */

using World_Of_Zuul___Base_Code.Items;
using World_Of_Zuul___Base_Code.Game;

// Defines class "Space" that models for rooms and space and is inherited from parent class "Node"
class Space : Node {
    private Inventory items = new Inventory(9999);
    private bool isShop;
    public double trashFactor;
    Random rnd = new Random(DateTime.Now.Millisecond);


    static readonly (string name, string description)[] trash = [
        ("Soda can", "It's a small metallic soda can."),
        ("MCDonalds food bag", "It's a paper bag, that smells like it once contained food."),
        ("Styrofoam", "It's a broken piece of styrofoam."),
        ("Straw", "Too bad it's not cardboard!"),
        ("Cigarette butt", "It's not even smoked all the way!"),
        ("Plastic bottle", "The bottle had water in it."),
        ("Candybar wrapper", "Was it dark or white chocolate?"),
        ("Plastic cup", "It has \"Royal Pilsner\" on it.")
    ];

    // Constructor 
    public Space (String name, double _trashFactor = 0, bool _isShop = false) : base(name) {
        trashFactor = Convert.ToDouble(_trashFactor);
        Reset(trashFactor); // (Re)generate the trash in the space.

        isShop = _isShop;
    } 

    public int GetRandomNumber(int minimum,int maximum) {
        Random rnd = new Random();
        int Number = rnd.Next(minimum,maximum+1);
        return Number;
    }

    public Inventory GetItems() {
        return items;
    }

    public bool GetIsShop() {
        return isShop;
    }

    // Add a new item to the Space object's inventory.
    // Parameter 'item': the item that you want to add to the inventory.
    public void AddItem(Item item) {
        items.AddToInventory(item);
    }

    // Remove an item from the Space object's inventory.
    // Parameter 'item': a reference from 'Items', of the item that you want to remove from the inventory.
    public void RemoveItem(Item item) {
        items.RemoveFromInventory(item);
    }

    // Reset the area. Resets it's inventory, so it's empty but keeps the original size.
    public void Reset(double trashFactor){
        //items = new Inventory(items.maxSize);

        int trashCount = (int) (10 * rnd.NextDouble() * trashFactor);
        for (int i = 0; i < trashCount; i++) {
            
            var (trashName, trashDescription) = trash[GetRandomNumber(0, trash.Length - 1)];

            Item newTrash = new Item(trashName, trashDescription, 1);
            items.AddToInventory(newTrash);
        }
    }

    // Welcome method welcoming the user into the area
    public void Welcome() {
        // Generate a description of the space using the AIManager.
        string prompt = $"Create a consise yet engaging/fun description of a place named '{name}' that includes sensory details and atmosphere, with a focus on the consequences of garbage. The area contains {items.GetInventory().Count} pieces of trash. Only 20-30 words";
        
        // Placeholder description in case API key is not defined. 
        string description = "OpenAPI key is missing. Descriptions will not be generated.";

        try {
            description = AIManager.GetInstance().Generate(prompt);
        } catch (Exception e) { // Probably bad pracise to catch all exceptions
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(e.Message);
            Console.ResetColor();
        }
        // Print the AI-generated description.
        WriteSlow("There are "+ items.GetInventory().Count  + " pieces of trash in this area.");
        Console.Write("\n");

        // If there are any placed items in the space, print them.
        if (items.GetPlacableInventory().Count > 0) 
        {
            WriteSlow("This area has the following placed items:");

            foreach (var item in items.GetPlacableInventory()) 
            {
                WriteSlow($"- {item.name} - {item.description}");
            }
            Console.Write("\n");
        }

        
        // Display available exits for interaction.
        WriteSlow("Current exits are:");
        int i = 1;
        foreach (Node edge in edges.Values) {
            WriteSlow($" {i}. "+edge.GetName());
            i++;
        }
        Console.Write("\n");
    }
    // empty Goodbye method presumably to bid user farewell upon leaving room  
    public void Goodbye () {}

    // Allows user to move into other spaces
    public override Node? FollowEdge (string direction) {
        return base.FollowEdge(direction);
    }

    static void WriteSlow(string text) {
        foreach (char character in text) {
            Console.Write(character);
            Thread.Sleep(15);
        }
        Console.Write("\n");
    }

    // For the map to check if two spaces are connected.
    public bool IsConnectedTo(Space other)
    {
        return edges.Any(edge => edge.Value == other);
    }

}
