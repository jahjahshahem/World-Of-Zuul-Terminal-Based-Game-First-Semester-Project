/* Command for exiting program
 */

class CommandExit : BaseCommand, ICommand {
  // Set the game to "done" state using context object, to exit the game
  public void Execute (Context context, string command, string[] parameters) {
    context.MakeDone();
  }
}
