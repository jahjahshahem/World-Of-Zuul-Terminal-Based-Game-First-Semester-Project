using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace World_Of_Zuul___Base_Code.Items {
    // A class to handle lists of items.
    public class Inventory {
        // A list of Items in the inventory.
        private List<Item> _items;
        // The maximum size of the inventory, in case you want to limit the player.
        public int maxSize;
        // A list of placable items in the inventory
        private List<Item> _placableItems;

        // Constructor to create a new Inventory object. The (maximum) size can be either null or between 1 and 99.
        public Inventory(int? size) {
            maxSize = size ?? 8;
            _items = new List<Item>();
            _placableItems = new List<Item>();
        }

        // Returns the items in the inventory object.
        public List<Item> GetInventory() {
            return _items;
        }

        public List<Item> GetPlacableInventory() {
            List<Item> placableItems = new List<Item>();
            foreach (Item item in _items) {
                if (item.isPlacable) {
                    placableItems.Add(item);
                }
            }
            return placableItems;
        }

        // Add a new item to the inventory.
        public void AddToInventory(Item item) {
            _items.Add(item);
        }

        // Remove an item from the inventory. 'item' should be a reference from 'getInventory()'.
        public void RemoveFromInventory(Item item) {
            _items.Remove(item);
        }

        // Set a new maximum size of the inventory.
        // Value: if there's no limit, set to 'null', otherwise it must be between 1 and 99 (inclusive).
        // Exception 'ArgumentOutOfRangeException': thrown if the given size has a too large or too small value.
        public void SetMaxSize(int? size) {
            if (!size.HasValue || (size >= 1 && size <= 99)) {
                maxSize = size ?? 8;
            } else {
                throw new ArgumentOutOfRangeException($"Value of {nameof(size)} in method {nameof(SetMaxSize)} is out of range."
                                                      + "Please provide a new value between 1 and 99 (inclusive). ");
            }
        }
    }
}
