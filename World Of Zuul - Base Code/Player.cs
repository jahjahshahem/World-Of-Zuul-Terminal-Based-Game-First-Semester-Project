/* Main Player class for player. */
using World_Of_Zuul___Base_Code.Items; 

public class Player {

    // Attributes for Player.
    private Inventory _inventory;
    public uint score;
    public int playerTurn;

    // Constructor.
    public Player()  {
        _inventory = new Inventory(8); // Max items 8.
        score = 0; // Score starts at 0. 
    }

    // Methods.
    public void PickUp(Item item) {
        _inventory.AddToInventory(item);
    }
    public Inventory GetInventory() {
        return _inventory;
    }

}