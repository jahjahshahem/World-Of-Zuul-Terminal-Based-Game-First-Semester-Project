// Fallback for when a command is not implemented.
class CommandUnknown : BaseCommand, ICommand {
  // Handle an unknown command.
  // Param "context": the game's current context.
  // Param "command": the command that was attempted to be executed by the player.
  // Param "parameters": the parameters to the command.
  public void Execute (Context context, string command, string[] parameters) {
    Console.WriteLine("Woopsie, I don't understand '"+command+"' 😕");
  }
}
