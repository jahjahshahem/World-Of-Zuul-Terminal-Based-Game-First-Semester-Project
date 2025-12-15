/* Command for printing the player inventory.
 */

using World_Of_Zuul___Base_Code.Items;

class CommandShop : BaseCommand, ICommand {
  Shop? shop;  
  public CommandShop () {
    description = "Show shop";
  }

  public void Execute (Context context, string command, string[] parameters) {
    // Make sure player is at a shop space.
    if (!context.GetCurrent().GetIsShop()) {
      Console.WriteLine("You are not at a shop.");
      return;
    }

    shop = new Shop(context); // Initialized each command execution. Horrible aaaa

    // Read inventory of player and print nicely.
    List<Item> items = context.GetPlayer().GetInventory().GetInventory();
    int? maxSize = context.GetPlayer().GetInventory().maxSize;

    // Console.WriteLine("Welcome to the shop!");
    Console.WriteLine("You have " + items.Count + " peices trash in your inventory.\n");

    // Console.WriteLine("Items you can buy:\n");

    shop.DisplayOptions();

    Console.WriteLine("\nUse command 'buy' to purchase an item.");
  }
}
