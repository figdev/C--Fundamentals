// comment for initialization

using System; // "Console.WriteLine" doesnt need System. if "using System;" is present

namespace Scratching2 {
    public class Program {
        public static void Main(String[] args)
        {
            Console.WriteLine("What is your name?");
            Console.Write("Your first name: ");
            string firstName = Console.ReadLine();
            Console.Write("Your last name: ");
            string lastName = Console.ReadLine();
            Console.WriteLine("Hello " + firstName + " " + lastName + "!");
        }
    }
}
