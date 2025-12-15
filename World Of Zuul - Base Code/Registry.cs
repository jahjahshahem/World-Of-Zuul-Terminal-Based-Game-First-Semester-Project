/* Command registry
 */

class Registry {
  // Define the context of which the registry exists, the fallback for unknown commands and the commands dictionary.
  Context context;
  ICommand fallback;
  Dictionary<string, ICommand> commands = new Dictionary<string, ICommand>();
  
  public Registry (Context context, ICommand fallback) {
    this.context = context;
    this.fallback = fallback;
  }
  
  // Add command to registry.
  public void Register (string name, ICommand command) {
    commands.Add(name, command);
  }
  
  // Run command with potential parameters.
  public void Dispatch (string line) {
    string[] elements = line.Split(" ");
    string command = elements[0];
    string[] parameters = GetParameters(elements);
    (commands.ContainsKey(command) ? GetCommand(command) : fallback).Execute(context, command, parameters);
  }
  
  // Get an existing command from name.
  public ICommand GetCommand (string commandName) {
    return commands[commandName];
  }
  
  // Get all commands.
  public string[] GetCommandNames () {
    return commands.Keys.ToArray();
  }
  
  // Helpers
  
  // Get parameters from input.
  private string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}

