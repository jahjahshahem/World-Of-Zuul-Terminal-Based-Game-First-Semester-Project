/* World class for modeling the entire in-game world
 */



// Deklaration af klasse 
using System.Reflection.Metadata;

class World
{
  // Variables
  static int SPACES_IN_WORLD = 10;    // Number of spaces in the world when generated.

  // Space Names
  static readonly string[] spaceNames = [
    "Forest", "Cave", "Beach", "Hill", "Mountain",
    "Lake", "Subway", "Downtown", "Park", "Mall",
    "School", "Suburb", "Hospital", "Graveyard", "Factory",
    "Public Toilet", "Library", "Dave's House", "Eiffel Tower"
   ];

  // Edge Names
  static readonly string[] edgeNames = [
    "Path", "Road", "Trail"
  ];

  // NPC Names and Personalities
  static readonly (string name, string personality)[] npcs = [
    ("Jimbob", "Friendly shop keeper"),
    ("Dawson", "Mysterious wanderer"),
    ("Dave", "Grumpy old man"),
    ("Nobert", "Helpful guide"),
    ("Frank", "Suspicious merchant"),
    ("Mrs. Chimkin", "Lost tourist"),
    ("Obama", "Wise former president"),
    ("Chandler", "Sarcastic joker"),
    ("Your mom", "Cheerful but strict"),
    ("The Rock", "Strong and silent type")
  ];


  Space entry;
  public readonly Space[,] worldGrid;

  // Oprettelse af spaces
  public World()
  {
    entry = new Space("Shop", 0, true);
    worldGrid = GenerateWorld();
  }

  public Space[,] GenerateWorld(int? seed = null)
  {
    Random rnd = new Random(seed ?? DateTime.Now.Millisecond);
    int gridSize = (int)Math.Sqrt(SPACES_IN_WORLD);
    Space[,] grid = new Space[gridSize, gridSize];
    List<string> usedNames = new List<string>();
    List<string> usedNPCs = new List<string>();

    // Create spaces in grid
    for (int x = 0; x < gridSize; x++)
    {
      for (int y = 0; y < gridSize; y++)
      {
        string spaceName = x == 0 && y == 0 ? "Shop" : spaceNames[rnd.Next(0, spaceNames.Length)];
        while (usedNames.Contains(spaceName))
        {
          spaceName = spaceNames[rnd.Next(0, spaceNames.Length)];
        }
        usedNames.Add(spaceName);

        Space space = x == 0 && y == 0 ? entry : new Space(spaceName, rnd.NextDouble());
        space.Reset(space.trashFactor);
        grid[x,y] = space;

        // Randomly add NPC (30% chance)
        if (rnd.NextDouble() < 0.3 && npcs.Length > usedNPCs.Count)
        {
          var npc = npcs[rnd.Next(0, npcs.Length)];
          while (usedNPCs.Contains(npc.name))
          {
            npc = npcs[rnd.Next(0, npcs.Length)];
          }
          usedNPCs.Add(npc.name);
          
          NPC npcSpace = new NPC(npc.name, npc.personality);
          space.AddEdge("Talk to " + npc.name, npcSpace);

          npcSpace.AddEdge("Back to " + space.GetName(), space);
          
        }
      }
    }

    // Connect spaces in grid
    for (int x = 0; x < gridSize; x++)
    {
      for (int y = 0; y < gridSize; y++)
      {
        // Connect right if not on edge
        if (x < gridSize - 1 && rnd.NextDouble() > 0.3)
        {
          string edgeName = edgeNames[rnd.Next(0, edgeNames.Length)];
          grid[x,y].AddEdge(edgeName + " to " + grid[x+1,y].GetName(), grid[x+1,y]);
          grid[x+1,y].AddEdge(edgeName + " to " + grid[x,y].GetName(), grid[x,y]);
        }

        // Connect down if not on edge
        if (y < gridSize - 1 && rnd.NextDouble() > 0.3)
        {
          string edgeName = edgeNames[rnd.Next(0, edgeNames.Length)];
          grid[x,y].AddEdge(edgeName + " to " + grid[x,y+1].GetName(), grid[x,y+1]);
          grid[x,y+1].AddEdge(edgeName + " to " + grid[x,y].GetName(), grid[x,y]);
        }
      }
    }

    return grid;
  }

  // Return the entry point of the world. If exists.
  public Space GetEntry()
  {
    return entry;
  }
}

