using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using World_Of_Zuul___Base_Code.Game;

// An non-player-character, that the player can talk to. Their name and speech is generated using AI.
internal class NPC : Node {
    private new readonly string name;
    private readonly string personality;

    public NPC(string name, string personality) : base(name) {
        this.name = name;
        this.personality = personality;
    }

    
    public void Talk() {
        // Using AIManager to generate an engaging line of dialogue for NPC.
        string prompt = $"Generate a consise and entertaining line of dialogue from an NPC. NPC name: {name}; NPC's personality: {personality}";
        string speech = "OpenAPI key is missing. My NPC brain don't work without it :(";

        try {
            Console.Write($"{name}: ");
            speech = AIManager.GetInstance().Generate(prompt);
        } catch (Exception) { // Probably bad pracise to catch all exceptions
            Console.WriteLine(speech);
        }

    }
}

