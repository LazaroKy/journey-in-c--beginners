// Learn to make decisions in your C# programs by mastering if, else if, switch, and ternary operator concepts.

// int a = 10;
// int b = 20;

// // Equality operator
// Console.WriteLine("a == b: " + (a == b)); // False
// // Inequality operator
// Console.WriteLine("a != b: " + (a != b)); // True
// // Greater than operator
// Console.WriteLine("a > b: " + (a > b)); // False
// // Less than operator
// Console.WriteLine("a < b: " + (a < b)); // True
// // Greater than or equal to operator
// Console.WriteLine("a >= b: " + (a >= b)); // False
// // Less than or equal to operator
// Console.WriteLine("a <= b: " + (a <= b)); // True

//If-else condition

// int starCount = 10;
// if (starCount > 5)
// {
//     Console.WriteLine("More than 5 stars on radar."); // Condition true
// }
// else
// {
//     Console.WriteLine("5 or fewer stars on radar."); // Condition false
// }
// if (starCount >= 5)
// {
//     Console.WriteLine("More than 5 stars on radar.");
// }
// else if (starCount == 0)
// {
//     Console.WriteLine("No stars on radar.");
// }
// else
// {
//      Console.WriteLine("5 or fewer stars on radar.");
// }

//Switch case
// string missionPhase = "A";
// // Check the mission phase
// switch (missionPhase)
// {
//     case "A":
//         Console.WriteLine("Exploration Phase: Gathering data.");
//         break;
//     case "B":
//         Console.WriteLine("Analysis Phase: Processing data.");
//         break;
//     default:
//         Console.WriteLine("Unknown mission phase.");
//         break;
// }

//The ternary operator
int fuelLevel = 30;
// TODO: Use the ternary operator to determine if fuel level is above 25
string fuelStatus = (fuelLevel >25) ? "Fuel level sufficient" : "Needs refueling";

Console.WriteLine(fuelStatus); // Output based on condition