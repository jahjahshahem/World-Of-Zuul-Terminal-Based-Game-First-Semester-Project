/* Help command
 */

// Defines class "Commandhelp" which inherits from BaseCommand.
class CommandHelp : BaseCommand, ICommand {
  Registry registry;
  
  // Allows Commandhelp to access object Registry for available commands (also constructor which sends a help message).
  public CommandHelp (Registry registry) {
    this.registry = registry;
    this.description = "Display a help message";
  }
  
  // Sorts commands in alphabetic order and executes helpcommand.
  public void Execute (Context context, string command, string[] parameters) {
    string[] commandNames = registry.GetCommandNames();
    Array.Sort(commandNames);
    
    // Find max length of command name.
    int max = 0;
    foreach (String commandName in commandNames) {
      int length = commandName.Length;
      if (length>max) max = length;
    }
    
    // Present list of commands.
    Console.WriteLine("Commands:");
    foreach (String commandName in commandNames) {
      string description = registry.GetCommand(commandName).GetDescription();
      Console.WriteLine(" - {0,-"+max+"} "+description, commandName);
    }
  }
}
