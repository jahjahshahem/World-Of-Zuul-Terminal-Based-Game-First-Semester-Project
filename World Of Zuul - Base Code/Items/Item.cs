using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenAI.Assistants;

namespace World_Of_Zuul___Base_Code.Items {
    // A class to handle individual items, like trash, trashcans, etc.
    public class Item {
        // The name of the item, as shown to the player.
        // Exception 'ArgumentNullException': thrown if the set value is empty or just whitespaces.
        private string _name = "";
        public string name {
            get {
                return _name;
            }
            set {
                if (!string.IsNullOrWhiteSpace(value)) {
                    _name = value;
                } else {
                    throw new ArgumentNullException($"The variable {nameof(_name)} in class {nameof(Item)} cannot be empty or just whitespaces. "
                                                    + "Please assign it a new value, that is at least one character (non-whitespace) long.");
                }
            }
        }
        // The description of the item, as displayed in the shops.
        // Exception 'ArgumentNullException': thrown if the set value is empty or just whitespaces.
        private string _description = "";
        public string description { 
            get {
                return _description;
            }
            set {
                if (!string.IsNullOrWhiteSpace(value)) {
                    _description = value;
                } else {
                    throw new ArgumentNullException($"The variable {nameof(_description)} in class {nameof(Item)} cannot be empty or just whitespaces. "
                                                    + "Please assign it a new value, that is at least one character (non-whitespace) long.");
                }
            }
        }

        // The value of the item. The currency is 'trash' items.
        // Exception 'InvalidOperationException': thrown if you try to get the value, but it's null.
        private int? _value;
        public int? value {
            get {
                if (_value != null) {
                    return _value;
                } else {
                    throw new InvalidOperationException($"The variable {nameof(_value)} in class {nameof(Item)} cannot be accessed when null. "
                                                        + "Please assign it a value before you use the get method.");
                }
            }

            set {
                _value = value;
            }
        }

        // Whether the item can be placed in the world or not.
        private bool _isPlacable;
        public bool isPlacable {
            get {
                return _isPlacable;
            }
            set {
                _isPlacable = value;
            }
        }

        // The score boost the item gives to the player.
        private uint _passiveScore;
        public uint passiveScore {
            get {
                return _passiveScore;
            }
            set {
                _passiveScore = value;
            }
        }

        // Constructor for the Item class. 'value' defaults to null.
        public Item(string itemName, string itemDescription, int? itemValue=null, bool itemPlacable=false, uint scoreBoost=0) {
            name = itemName;
            description = itemDescription;
            value = itemValue;
            isPlacable = itemPlacable;
            passiveScore = scoreBoost;
        }
    }
}
