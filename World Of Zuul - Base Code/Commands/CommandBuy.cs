/* Command for printing the player inventory.
 */

using World_Of_Zuul___Base_Code.Items;

class CommandBuy : BaseCommand, ICommand {
  public CommandBuy () {
    description = "Buy an item from the shop";
  }

  public void Execute (Context context, string command, string[] parameters) {
    // Make sure player is at a shop space.
    if (!context.GetCurrent().GetIsShop()) {
      Console.WriteLine("You are not at a shop.");
      return;
    }

    if (GuardEq(parameters, 1)){
      Console.WriteLine("Please specify the item number you want to buy.");
      return;
    }

    int choice;
    try {
        choice = int.Parse(parameters[0]);
    } catch (FormatException) {
        Console.WriteLine("Please enter a valid number.");
        return;
    }
    Shop shop = new Shop(context);

    shop.HandlePurchase(choice, context.GetPlayer().GetInventory());
  }
}
