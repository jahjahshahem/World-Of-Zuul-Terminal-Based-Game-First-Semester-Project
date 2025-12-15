/* Command for printing the player inventory.
 */

using World_Of_Zuul___Base_Code.Game;
using World_Of_Zuul___Base_Code.Items;

class CommandInventory : BaseCommand, ICommand {
  public CommandInventory () {
    description = "Show inventory";
  }

  public void Execute (Context context, string command, string[] parameters) {
    // Read inventory of player and print nicely.
    List<Item> items = context.GetPlayer().GetInventory().GetInventory();
    int? maxSize = context.GetPlayer().GetInventory().maxSize;
        Console.WriteLine($"Your current score: {context.GetPlayer().score} | Highscore: {DBManager.GetInstance().LoadHighscore()}");
    Console.WriteLine("Inventory Contents:");
    if (items.Count == 0) {
      Console.WriteLine("  [Empty]");
    } else {
      for (int i = 0; i < items.Count; i++) {
        Item item = items[i];
        Console.WriteLine($"  {i + 1}. {item.name} - {item.description}");
        }
    }
            
    // Display the inventory count and capacity
    string capacityInfo = maxSize.HasValue ? $"{items.Count}/{maxSize}" : $"{items.Count} (No Limit)";
    Console.WriteLine($"Inventory Size: {capacityInfo}");
  }
}
