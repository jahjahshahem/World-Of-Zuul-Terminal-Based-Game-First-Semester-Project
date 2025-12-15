/* Main class for launching the game
 */

using World_Of_Zuul___Base_Code.Game;

class Game {
    static readonly uint GAME_OVER_TRASH_COUNT = 32;
    static World    world    = new World();
    static Context  context  = new Context(world.GetEntry());
    static ICommand fallback = new CommandUnknown();
    static Registry registry = new Registry(context, fallback);
    

    // Shortcut to access the DBManager singleton.
    static DBManager dbManager => DBManager.GetInstance();
  
    private static void InitRegistry () {
    ICommand cmdExit = new CommandExit();
    ICommand cmdGo = new CommandGo();
    registry.Register("exit", cmdExit);
    registry.Register("quit", cmdExit);
    registry.Register("bye", cmdExit);
    registry.Register("go", cmdGo);
    registry.Register("talk", cmdGo);
    registry.Register("help", new CommandHelp(registry));

    // Register "custom" commands.
    registry.Register("pickup", new CommandPickUp());
    registry.Register("place", new CommandPlace());
    registry.Register("inventory", new CommandInventory());
    registry.Register("shop", new CommandShop());
    registry.Register("buy", new CommandBuy());
    registry.Register("map", new CommandMap());
    }

    static void saveScore() {
        dbManager.SaveScore(context.GetPlayer().score);
    }
  
    static void Main (string[] args) {
        context.WorldGrid = world.worldGrid;

        // Init AIManager and catch exception if API key is not set.
        try {
            AIManager.GetInstance();
        } catch (Exception e) {
            Console.WriteLine(e.Message);
        }

        Console.WriteLine("Welcome to the World of Garbage!");
        
        InitRegistry();
        context.GetCurrent().Welcome();
        
        while (context.IsDone()==false) {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line!=null) registry.Dispatch(line);

            saveScore();

            // Check game over condition
            (bool hasTooMuchTrash, Space? problematicSpace) = context.CheckTooMuchTrash(GAME_OVER_TRASH_COUNT);
            if (hasTooMuchTrash) {
                Console.WriteLine($"{(problematicSpace != null ? problematicSpace.GetName() : "The world")} has overflown with trash! 😭\n");
                Console.WriteLine($"Final score: {context.GetPlayer().score}");
                uint highscore = dbManager.LoadHighscore();
                Console.WriteLine($"Highscore: {highscore}\n");
                if (context.GetPlayer().score >= highscore && highscore != 0) {
                    Console.WriteLine("New highscore! 🎉");
                }
                
                context.MakeDone();
            }
        }
        Console.WriteLine("Game Over 😥");
    }
}
