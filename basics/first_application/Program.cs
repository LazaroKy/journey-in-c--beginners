// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Greetings from Planet Earth!");
//Declaring variable
//string name = "Lázaro";
//int age = 900;
//double rate = 5.0;
//bool isTall = true;
//char gender ='M';
//var eatALot = true;

//Console.WriteLine(name);
//Console.WriteLine(age);
//Console.WriteLine(rate);
//Console.WriteLine(isTall);
//Console.WriteLine(gender);
//Console.WriteLine(eatALot);

//Printing variables whitin sentence 
//String Concatenation: Joining different pieces of text and variables into a single string.
//String Interpolation: Embedding variables directly within a string in a clean and readable way.

//Concatenation:
//Console.WriteLine("Name: "+ name +", age: "+age);

//Interpolation
//Console.WriteLine($"Rate: {rate}, is tall: {isTall}, gender: {gender}");


//Type conversions
// Implicit type conversion from int to double
//int starCountInt = 10;  
//double starDistanceDouble = starCountInt; // No data loss
//Console.WriteLine(starDistanceDouble); 

// Explicit type conversion from double to int using casting
//double missionDurationDouble = 7.5;
//int missionDurationInt = (int)missionDurationDouble; // Data loss after the decimal point
//Console.WriteLine(missionDurationInt); 

//Format precision of double values
//Console.WriteLine(missionDurationDouble.ToString("F2"));

// Performing basic mathematical operations
int fuelSum = 10 + 4; // Addition
int fuelDiff = 10 - 4; // Subtraction
int astroSnacks = 10 * 4; // Multiplication
double journeySplit = 10.0 / 4; // Division
double journeyRemainder = 10 % 4; // Remainder of Division (Modulus)

// Printing the results
Console.WriteLine(fuelSum);
Console.WriteLine(fuelDiff);
Console.WriteLine(astroSnacks);
Console.WriteLine(journeySplit);
Console.WriteLine(journeyRemainder);