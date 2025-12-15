/* Command for picking up trash.
 */

using System.Runtime.CompilerServices;
using World_Of_Zuul___Base_Code.Items;

class CommandPickUp : BaseCommand, ICommand {
  public CommandPickUp () {
    description = "Pick up trash";
  }

  // Add trash to inventory and remove from space.
  public void Execute (Context context, string command, string[] parameters) {
    List<Item> items = context.GetCurrent().GetItems().GetInventory();
    Inventory playerInventory = context.GetPlayer().GetInventory();

  // Ensure there are items to pick up.
   if (items.Count == 0) {
      Console.WriteLine("There is no trash to pick up 🤔");
      return;
  }

  // Ensure there is space in the inventory.
  if (playerInventory.GetInventory().Count >= playerInventory.maxSize) {
      Console.WriteLine("You can't pick up more trash, your inventory is full 🤔");
      return;
  }

  // Get amount of trash to pickup, default to 1, "all" to pick up all trash.
  int amount = 1;
  if (parameters.Length > 0) {
      if (parameters[0].ToLower() == "all") {
          amount = items.Count;
      } else {
          // Try to parse the amount of trash to pick up.
          if (!int.TryParse(parameters[0], out amount)) {
              Console.WriteLine("Invalid amount of trash to pick up 🤔 Weirdo");
              return;
          }
      }
  }

  // Clamp amount to be within the bounds of the items list.
  amount = Math.Clamp(amount, 1, items.Count);

  // Pickup trash.
  for (int i = 0; i < amount; i++) {
      // MAke sure there is space in the inventory.
        if (playerInventory.GetInventory().Count >= playerInventory.maxSize) {
            Console.WriteLine("Now your inventory is full 🤓");
            break;
        }

      Item trash = items[0];
      playerInventory.AddToInventory(trash);
      context.GetCurrent().GetItems().RemoveFromInventory(trash);
      Console.WriteLine($"You picked up \"{trash.name}\" 🚮");
      context.GetPlayer().score++;
  }

  // Display the inventory count.
  string capacityInfo = $"{playerInventory.GetInventory().Count}/{playerInventory.maxSize}";
  Console.WriteLine($"Inventory Size: {capacityInfo}");

  }

}
