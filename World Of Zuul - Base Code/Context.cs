// Context class to hold all context relevant to a session.


class Context {
    // Holds the player object.
    Player player = new Player();
    Space current;
    bool done = false; // Game over.
    public uint turnCounter { get; set; } = 0;
    public Space[,] WorldGrid { get; set; }

    // Context constructor.
    // Param "node": the initial Space, that the game should start at.
    public Context(Space node) {
        current = node;
        WorldGrid = new Space[1, 1];
    }

    // Get the currently active space.
    public Space GetCurrent() {
        return current;
    }

    // Get the player score.
    public Player GetPlayer() {
        return player;
    }

    // Switch to make another Space the active one.
    // Param "direction": the name of the next area.
    public void Transition(string direction, Context context) {
        var nextLocation = current.FollowEdge(direction);

        if (nextLocation is NPC npc) {
            npc.Talk();
            nextLocation = current;
        } else {
            if (context.turnCounter % 5 == 0) {
                Console.WriteLine("The world is getting dirtier! 🤢");
                foreach (var space in context.WorldGrid) {
                    space.Reset(space.trashFactor);
                }
            }
        }

        // Add passive score from placed items in the world.
        uint bonusScore = 0;
        foreach (var space in context.WorldGrid) {
            var placables = space.GetItems().GetPlacableInventory();
            foreach (var item in placables) {
                bonusScore += item.passiveScore;
            }
        }
        context.GetPlayer().score += bonusScore;

        if (nextLocation is Space next) {
            current.Goodbye();

            current = next;
            current.Welcome();
        }
        else {
            Console.WriteLine("You are confused, and walk in a circle looking for '" + direction + "'. In the end you give up 😩");
        }
    }

    // End the game.
    public void MakeDone() {
        done = true;
    }

    // Check if the game is over.
    public bool IsDone() {
        return done;
    }

    public (bool hasTooMuchTrash, Space? problematicSpace) CheckTooMuchTrash(uint game_over_trash_count) {
        foreach (var space in WorldGrid) {
            int spaceTrashCount = 0;
            foreach (var item in space.GetItems().GetInventory()) {
                if (!item.isPlacable) {
                    spaceTrashCount++;
                }
            }
            if (spaceTrashCount > game_over_trash_count) {
                return (true, space);
            }
        }
        return (false, null);
    }
}

