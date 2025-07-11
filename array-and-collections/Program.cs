// Define an array with 5 star distances
//int[] starDistances = new int[5] { 10, 20, 30, 40, 50 };
//5 Elements, 4 index

// Print the first star distance
//Console.WriteLine(starDistances[0]);
//Console.WriteLine(starDistances[3]);

//Modify the declaration to create an empty array with a length of 5
// int[] starDistances = new int[5];

// TODO: Fill the array with the values 10, 20, 30, 40, and 50
// starDistances[0] = 10;
// starDistances[1] = 20;
// starDistances[2] = 30;
// starDistances[3] = 40;
// starDistances[3+1] = 50;

// // Printing the last item in the array
// Console.WriteLine(starDistances[4]);  

//Multidimensional Array 

// Define a 2x2 multidimensional array with coordinates
// int[,] starCoordinates = new int[2, 2] { { 1, 2 }, { 3, 4 } };
// // 1 2
// // 3 4
// // Print the coordinates of the first star
// Console.WriteLine(starCoordinates[0,0]);
// Console.WriteLine(starCoordinates[0,1]);

// TODO: Change the array to 3x3 and initialize with star coordinates
// int[,] starCoordinates = new int[3,3] { { 1, 2 ,3 }, { 4, 5, 6 }, {7, 8, 9} };

// // TODO: Print the 3 coordinates of the last star
// Console.WriteLine(starCoordinates[2,0]);
// Console.WriteLine(starCoordinates[2,1]);
// Console.WriteLine(starCoordinates[2,2]);

// //Change element of a multidimensional array
// starCoordinates[1,1] = 40;
// Console.WriteLine(starCoordinates[1,1]);

// // Define a list with initial items
// List<string> spaceCargo = new List<string> { "Oxygen", "Fuel", "Food" };

// // Add an item to the list
// spaceCargo.Add("Water");

// Console.WriteLine(spaceCargo[3]);

// spaceCargo.Remove("Fuel");

// Console.WriteLine(spaceCargo[0]);
// Console.WriteLine(spaceCargo[1]);
// Console.WriteLine(spaceCargo[2]);

// Define a HashSet with 3 initial items
// HashSet<string> discoveredPlanets = new HashSet<string> { "Mercury", "Venus", "Earth" };
// // Try to add a duplicated item 
// discoveredPlanets.Add("Venus");  

// // Check if the item exists
// Console.WriteLine("Is planet in set: " +  discoveredPlanets.Contains("Venus")); 
// // Output: True
// // Count items in the HashSet
// Console.WriteLine("Number of planets: " + discoveredPlanets.Count); 


//Dictionaries

// Define a dictionary with initial key-value pairs -|Map
// Dictionary<string, int> planetMoons = new Dictionary<string, int>
// {
//     { "Earth", 1 },
//     { "Mars", 2 },
//     { "Jupiter", 79 }
// };
// planetMoons.Add("Saturn", 83);

// Console.WriteLine($"Saturn has {planetMoons["Saturn"]} moons.");

// planetMoons.Remove("Mars");

// Console.WriteLine($"Is Mars still in the dictionary? {planetMoons.ContainsKey("Mars")}");
