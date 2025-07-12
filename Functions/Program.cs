
Console.WriteLine("Functions in C#");
//parameters, setting parameters as optional, passing arguments

//Defining a function 
// string MissionStatus()
// {
//     return "All systems go";
// }
// //returnType functionName(args){.. return type;}

// //call functions and assign the result to a variable
// string status = MissionStatus();
// Console.WriteLine(status);

// //Function can have not return value
// void PrintHelloWorld()
// {
//     Console.WriteLine("Hello, World!");
// }
// PrintHelloWorld();


//Function parameters
// void SenderMessage(string message)
// {
//     Console.WriteLine("Message: " + message);
// }
// SenderMessage("Hi, good moorning");


//Named parameters

void Navigate(string destination, int speed)
{
    Console.WriteLine("Navigating to " + destination + " at speed " + speed);
}

// Call the Navigate function with named arguments `destination: "Mars"` and `speed: 10`
Navigate(destination:"Mars", speed: 10);