// comment for initialization

using System; // "Console.WriteLine" doesnt need System. if "using System;" is present

namespace MontyHallParadox {
    public class Program {
        public static void Main(String[] args)
        {
            var items = new List<string> { "1", "2", "3" };
            var rng = Random.Shared;
            string pick = items[rng.Next(items.Count)];

            string firstDoorPicked = Console.ReadLine("Pick a door: ");

            while (firstDoorPicked != "1" && firstDoorPicked != "2" && firstDoorPicked != "3") {
                Console.WriteLine("Invalid input. Please pick a door: ");
                firstDoorPicked = Console.ReadLine();
            }
            
        }
    }
}
