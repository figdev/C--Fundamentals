using System;

int prizeDoor = Random.Shared.Next(1, 4);

Console.WriteLine("One door hides a car. The other two hide goats.");

int chosenDoor;
while (true)
{
    Console.Write("Pick door 1, 2, or 3: ");
    string? input = Console.ReadLine();
    if (input is null)
        return;

    if (int.TryParse(input, out chosenDoor) && chosenDoor >= 1 && chosenDoor <= 3)
        break;
}

// Monty can only open an unchosen door that hides a goat.
int[] possibleDoors = new int[2];
int count = 0;
for (int door = 1; door <= 3; door++)
{
    if (door != chosenDoor && door != prizeDoor)
        possibleDoors[count++] = door;
}

int openedDoor = possibleDoors[Random.Shared.Next(count)];
int otherDoor = 6 - chosenDoor - openedDoor; // 1 + 2 + 3 = 6

Console.WriteLine($"Monty opens door {openedDoor}. There's a goat!");

int finalDoor;
while (true)
{
    Console.Write($"Stay with door {chosenDoor} or switch to door {otherDoor}? ");
    string? input = Console.ReadLine();
    if (input is null)
        return;

    string choice = input.Trim().ToLowerInvariant();
    if (choice == "stay" || choice == "switch")
    {
        finalDoor = choice == "switch" ? otherDoor : chosenDoor;
        break;
    }

    Console.WriteLine("Type 'stay' or 'switch'.");
}

Console.WriteLine($"The car was behind door {prizeDoor}.");
Console.WriteLine(finalDoor == prizeDoor ? "You won the car!" : "You got a goat!");