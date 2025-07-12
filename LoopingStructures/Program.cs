
using System.Text.Encodings.Web;

Console.WriteLine("Loop Structures");

//while loops
// Console.WriteLine("Let's go count 0 to 10");
// int countTen =0;

// while (countTen <= 10)
// {
//     Console.WriteLine(countTen);
//     countTen++;
// }

//Do-while loops

// int missionStep = 6;
// do // (execute at least once)
// {
//     Console.WriteLine("Step " + missionStep + " completed");
//     missionStep++;
// }
// while (missionStep <= 1);

//For loop

// int countList = 9;
// for (int navPoint = 1; navPoint <= countList; navPoint++) //initialization, condition and increment/decrement)
// {
//     // Print the current navigation point
//     Console.WriteLine("Navigating to point " + navPoint);
// } //the last is nine

// List<int> navPoints = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
// // TODO: Modify the loop to increment by 2 instead of 1
// for (int i = 0; i < navPoints.Count; i++)
// {
//     Console.WriteLine("Navigating to point " + navPoints[i]);
//     i++;
// } //the last also is nine 


//Foreach loop

// List<int> planetDistances = new List<int>() { 10, 20, 30, 40, 50 };

// // to iterate collection
// foreach (int distance in planetDistances)
// {
//     Console.WriteLine("Approaching planet at a distance of " + distance);
// }


//Mananaging loop control with continue and break statements
// For loop to check points
for (int checkPoint = 1; checkPoint <= 5; checkPoint++)
{
    if (checkPoint == 3)// Skip when checkPoint is 3
    {
        continue;
    }
    Console.WriteLine("Checking point " + checkPoint);

    if (checkPoint == 4)// Exit loop when checkPoint is 4
    {
        break;
    }
}