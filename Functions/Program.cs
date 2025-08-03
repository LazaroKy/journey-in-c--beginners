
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

// void Navigate(string destination, int speed)
// {
//     Console.WriteLine("Navigating to " + destination + " at speed " + speed);
// }
// // Call the Navigate function with named arguments `destination: "Mars"` and `speed: 10`
// Navigate(destination: "Mars", speed: 10);


//Optional Parameters 

// Define a function with an optional parameter
// void ReportStatus(string status, string level = "Normal") //level
// {
//     Console.WriteLine($"[{level}] {status}");
// }
// // Example usage of ReportStatus function
// ReportStatus("Engines are operational");
// ReportStatus("Oxygen level is low", "Alert");


//Passing Arguments by Value and Reference

// passed by value
// void RefuelByValue(int fuelLevel)
// {
//     fuelLevel += 10;
// }

// // passed by reference
// void RefuelByReference(ref int fuelLevel)
// {
//     fuelLevel += 10;
// }

// int spacecraftFuel = 50;

// // Passing the fuel level by value (original value remains unchanged)
// RefuelByValue(spacecraftFuel);
// Console.WriteLine($"Fuel level (value): {spacecraftFuel}"); // 50

// // Passing the fuel level by reference (original value is modified)
// RefuelByReference(ref spacecraftFuel);
// Console.WriteLine($"Fuel level (ref): {spacecraftFuel}"); // 60 

// TODO: Define an inline function to return "Ready for liftoff!"
string LaunchStatus()=> "Ready for liftoff!";
// TODO: Call the inline function and print the result
Console.WriteLine(LaunchStatus());