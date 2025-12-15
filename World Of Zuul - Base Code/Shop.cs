using System;
using System.Linq;
using System.Collections.Generic; // Needed for List
using World_Of_Zuul___Base_Code.Items;

class Shop
{
    // Attributes
    private Inventory _items;
    public Context _context;

    // Constructor
    public Shop(Context context)
    {
        _items = new Inventory(7);
        _context = context;
        InitializeShopItems(); // Add predefined items to the shop
    }

    // Initialize predefined items in the shop
    private void InitializeShopItems()
    {
        _items.AddToInventory(new Item("Trash bin", "Gives passive score each turn.", 10, true, 3)); 
        _items.AddToInventory(new Item("Running shoes", "Let's you walk further between turns", 0, true));      
        _items.AddToInventory(new Item("Poster", "\"Dont litter; be cool\"", 5, true, 1));       
    }

    // Display all available items with numbers
    public void DisplayOptions()
    {
        Console.WriteLine("Welcome to the shop! Here are your options:");
        int counter = 1;

        // Items
        foreach (Item item in _items.GetInventory())
        {
            Console.WriteLine($" {counter}. {item.name} - {item.value} Trash");
            counter++;
        }

        // Upgrades
        Inventory playerInventory = _context.GetPlayer().GetInventory();
        Console.WriteLine($" {counter}. Backpack Lvl {playerInventory.maxSize/8+1} - {playerInventory.maxSize} Trash");
    }

    // Buy an item based on player's choice
    public void HandlePurchase(int choice, Inventory playerInventory)
    {
        // Get all items in a list
        var shopItems = _items.GetInventory();

        if (choice >= 1 && choice <= shopItems.Count)
        {
            // Get the selected item
            Item selectedItem = shopItems[choice - 1];

            // Attempt to buy the item
            try
            {
                BuyItem(selectedItem, playerInventory);
                Console.WriteLine($"You successfully purchased: {selectedItem.name}");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
            }
        }
        else if (choice == shopItems.Count + 1) {
            // Upgrade backpack
            int trashCount = 0;
            foreach (Item element in playerInventory.GetInventory()) {
                if (!element.isPlacable)
                {
                    trashCount++;
                }
            }
            if (trashCount < playerInventory.maxSize) {
                Console.WriteLine($"Player doesn't have enough trash to buy backpack. Required: {playerInventory.maxSize}, Available: {trashCount}");
                return;
            }

            playerInventory.SetMaxSize(playerInventory.maxSize + 8);

            // Remove trash from inventory
            for (int i = playerInventory.GetInventory().Count; i > 0; i--) {
                playerInventory.RemoveFromInventory(playerInventory.GetInventory().First(x => !x.isPlacable));
            }


            Console.WriteLine($"You successfully purchased: Backpack Lvl {playerInventory.maxSize/8}");
        }
        else {
            Console.WriteLine("Invalid choice. Please try again.");
        }
    }

    // "buyItem" logic 
    public void BuyItem(Item item, Inventory inventory)
    {
        int trashCounter = 0;

        foreach (Item element in inventory.GetInventory())
        {
            if (!element.isPlacable)
            {
                trashCounter++;
            }
        }

        if (item.value <= trashCounter)
        {
            // Remove trash from inventory
            for (int i = item.value.GetValueOrDefault(0); i > 0; i--)
            {
                inventory.RemoveFromInventory(inventory.GetInventory().First(x => !x.isPlacable));
            }

            inventory.AddToInventory(item);
        }
        else
        {
            throw new ArgumentException($"Player doesn't have enough trash to buy {item.name}. Required: {item.value}, Available: {trashCounter}");
        }
    }

    public Inventory GetItems()
    {
        return _items;
    }
}
