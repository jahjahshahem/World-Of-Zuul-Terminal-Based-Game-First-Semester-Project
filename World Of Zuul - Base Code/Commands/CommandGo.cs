/* Command for transitioning between spaces
 */


class CommandGo : BaseCommand, ICommand {
  public CommandGo () {
    description = "Follow an exit";
  }

  // Execute the go command
  public void Execute (Context context, string command, string[] parameters) {
    // Make sure there are atleast one parameter.
    if (parameters.Length < 1) {
      Console.WriteLine("Go where?");
      
      // Run welcome method of current space.
      context.GetCurrent().Welcome();
      return;
    }

    // Get target space, combine all parameters into one string with spaces.
    string target = string.Join(" ", parameters);

    // Check if the player has the Running Shoes item. Skip every other turn.
    var runningShoes = context.GetPlayer().GetInventory().GetInventory().Find(x => x.name.ToLower() == "running shoes");
    if (runningShoes != null && context.GetPlayer().playerTurn % 2 == 0) {
      Console.WriteLine($"Turn {context.turnCounter} (Turn skipped by running shoes): ");
      context.GetPlayer().playerTurn++;
    } else {
      context.turnCounter++;
      context.GetPlayer().playerTurn++;
      Console.WriteLine($"Turn {context.turnCounter}: ");
    }

    context.Transition(target, context);

    if (target.ToLower() == "shop") {
      CommandShop shop = new CommandShop();
      shop.Execute(context, "shop", new string[0]);
    }
  }
}
