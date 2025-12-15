/* Command for placing items.
 */

using World_Of_Zuul___Base_Code.Items;

class CommandMap : BaseCommand, ICommand {
  public CommandMap () {
    description = "Show the map";
  }

  public void Execute(Context context, string command, string[] parameters) {

    // Get the current space name.
    string currentSpace = context.GetCurrent().GetName();

    // Find the longest space name.
    int maxSpaceName = 0;
    Space[,] grid = context.WorldGrid;
    for (int i = 0; i < grid.GetLength(0); i++) {
        for (int j = 0; j < grid.GetLength(1); j++) {
            maxSpaceName = Math.Max(maxSpaceName, grid[i, j].GetName().Length);
        }
    }

    // Text padding to ensure all spaces are centered.
    int cellWidth = maxSpaceName + 2;

    int gridSize = grid.GetLength(0);
    for (int y = 0; y < gridSize; y++) {
        for (int x = 0; x < gridSize; x++) {
            // Print the space name and color depending on if shop or current space.
            string spaceName = grid[x, y].GetName();
            if (spaceName == "Shop") {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(CenterText($"[{spaceName}]", cellWidth));
                Console.ResetColor();
            } else if (spaceName == currentSpace) {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(CenterText($"[{spaceName}]", cellWidth));
                Console.ResetColor();
            } else {
            Console.Write(CenterText($"[{spaceName}]", cellWidth));
            }

            // Check and print a horizontal connection.
            if (x < gridSize - 1 && grid[x, y].IsConnectedTo(grid[x + 1, y])) {
                Console.Write(new string('-', cellWidth / 2));
            }
            else {
                Console.Write(new string(' ', cellWidth / 2));
            }
        }
        Console.WriteLine(); // Newline after each row of spaces.

        // Print vertical connections if not the last row.
        if (y < gridSize - 1) {
            for (int x = 0; x < gridSize; x++) {
                Console.Write(new string(' ', cellWidth / 2));
                if (grid[x, y].IsConnectedTo(grid[x, y + 1])) {
                    Console.Write("|" + new string(' ', cellWidth - 1));
                }
                else {
                    Console.Write(new string(' ', cellWidth));
                }
            }
            Console.WriteLine();
        }
    }
}

// Center text with a width fitting the longest space name.
private string CenterText(string text, int width) {
    string content = text.Trim('[', ']'); // Temporary remove brackets.
    int padding = (width - content.Length - 2) / 2; // Remove 2 for brackets.
    string centeredContent = new string(' ', padding) + content + new string(' ', width - content.Length - 2 - padding); // Add padding to center text.
    return $"[{centeredContent}]"; // Add brackets back.
}


}

