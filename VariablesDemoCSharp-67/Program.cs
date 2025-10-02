namespace VariablesDemoCSharp_67;

class Program
{
    static void Main(string[] args)
    {
        //this is a comment
        
        //type - name - value
        
        //variables are camel case - thisIsAnExample

        char middleInitial = 'S';
        
        //declare a variable (creating a variable)

        char letter;
        
        //initializing a variable (giving a value)

        letter = 'H';

        string ourClassName = "CSharp-67";
        ourClassName = "C Sharp 67";

        int year = 2025;

        double average = 98.345;

        decimal accountBalance = 15000.34m;

        bool passwordCorrect = true;
        
        //string interpolation

        string message = $"Our class is called {ourClassName}.";

        Console.WriteLine(message);
        
        //take user input
        
        //first step - ask the user for their input

        Console.WriteLine("What is your name?");
        
        //second step - getting the user's input

        string userInput = Console.ReadLine();
        
        //third step - print the user's response using string interpolation

        Console.WriteLine($"Hello, {userInput}!");
    }
}
