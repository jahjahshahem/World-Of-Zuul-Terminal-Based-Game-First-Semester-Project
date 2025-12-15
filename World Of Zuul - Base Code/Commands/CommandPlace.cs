/* Command for placing items.
 */

using World_Of_Zuul___Base_Code.Items;

class CommandPlace : BaseCommand, ICommand {
  public CommandPlace () {
    description = "Place an item";
  }

  public void Execute (Context context, string command, string[] parameters) {
    Inventory inventory = context.GetPlayer().GetInventory();

    // Check if an argument has been given to the command.
    if (GuardEq(parameters, 1)) {
      Console.WriteLine("Please specify an item from your inventory to place 🤔");
      return;
    }

    // Find the item in the inventory.
    string placableName = parameters[0];
    Item? placable = inventory.GetInventory().Find(x => x.name.ToLower() == placableName.ToLower());

    // Check if item is in inventory
    if (placable == null || !inventory.GetInventory().Contains(placable)) {
      Console.WriteLine("You have no such item in your inventory 🤔");
      return;
    }

    // Add the item to the current space.
    context.GetCurrent().GetItems().AddToInventory(placable);

    // Remove the item from the player's inventory.
    context.GetPlayer().GetInventory().RemoveFromInventory(placable);
  }
}

