/* Baseclass for commands
Contains a description of the command and a method to check if the number of parameters is correct
 */

class BaseCommand {
  protected string description = "Undocumented";
  
  // Check if the number of parameters is correct
  protected bool GuardEq (string[] parameters, int bound) {
    return parameters.Length!=bound;
  }
  
  // Return the description of the command
  public String GetDescription () {
    return description;
  }
}
