//declare variables
string playerName = "adventurer";
string userChoice = "NONE";

//start programming
Console.Write("Welcome to the jungle\nWe got fun and games\nWe got everything you want\nHoney, we know the names\n\n");

Console.WriteLine("Wait... I don't actually know your name.");
Console.WriteLine("What is your name?");
Console.WriteLine("[Please enter your name, then press 'ENTER' on the keyboard]");

//Grab some user input
playerName = Console.ReadLine();
Console.WriteLine("\nWelcome to the jungle, " + playerName + "!");

//keep up the story
Console.WriteLine("" +
    "We approach a clearing in the jungle...\n" +
    "There seems to be a trail to the left...\n" +
    "And a cave entrance to the right...\n"
    );
Console.WriteLine("Which path do you chose?");
Console.WriteLine("Type 'left' to choose the path and go left or type 'right' to choose the cave and go right.");
userChoice = Console.ReadLine().ToLower();
Console.WriteLine("\nYou chose: " + userChoice + "\n");

//Select our path
if (userChoice == "left")
{
    //Go to the left
    Console.WriteLine("You take the path to the left. It leads you out of the jungle. You are safe to adventure another day!");

}
else if (userChoice == "right")
{
    //Go to the right
    Console.WriteLine("You take the path to the right. It leads you into a cave. There is a cave in and you are trapped!");
}
else
{
    userChoice = "NONE";
    Console.WriteLine("No, it looks like there's nowhere else to go other than left or right. going back has nothing for us and the foliage is far too dense, like you.");


    while (userChoice != "left" && userChoice != "right")
    {
        Console.WriteLine("Any other bright ideas?");
        userChoice = Console.ReadLine().ToLower();
        Console.WriteLine("\nYou chose: " + userChoice + "\n");
    }

    if (userChoice == "left" || userChoice == "Left")
    {
            //Go to the left
            Console.WriteLine("You take the path to the left. It leads you out of the jungle. You are safe to adventure another day!");

    }
    else if (userChoice == "right" || userChoice == "Right")
    {
            //Go to the right
            Console.WriteLine("You take the path to the right. It leads you into a cave. There is a cave in and you are trapped!");
    }
    else
    {
            Console.WriteLine("There's just no helping you, is there?");
    }
}
