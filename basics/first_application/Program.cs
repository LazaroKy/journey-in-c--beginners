// See https://aka.ms/new-console-template for more information
Console.WriteLine("Greetings from Planet Earth!");

string name = "Lázaro";
int age = 900;
double rate = 5.0;
bool isTall = true;
char gender ='M';
var eatALot = true;

Console.WriteLine(+name);
Console.WriteLine(age);
Console.WriteLine(rate);
Console.WriteLine(isTall);
Console.WriteLine(gender);
Console.WriteLine(eatALot);

//Printing variables whitin sentence 
//String Concatenation: Joining different pieces of text and variables into a single string.
//String Interpolation: Embedding variables directly within a string in a clean and readable way.

//Concatenation:
Console.WriteLine("Name: "+ name +", age: "+age);

//Interpolation
Console.WriteLine($"Rate: {rate}, is tall: {isTall}, gender: {gender}")