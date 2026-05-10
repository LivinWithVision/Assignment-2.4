
// 2.4.1

int arrayLength = 0;
int sum = 0;
Console.WriteLine("How many numbers would you like to add?");
arrayLength = Convert.ToInt32(Console.ReadLine());

int[] myArray = new int[arrayLength];
for (int i = 0; i < arrayLength; i++)
{
    Console.WriteLine($"Please enter element {i}:");
    myArray[i] = Convert.ToInt32(Console.ReadLine());
    sum += myArray[i];
}
Console.WriteLine($"Sum of all elements stored in the array is: {sum}");

//2.4.2

int[] testData = new int[3];
int largestNumber = 0;
Console.WriteLine("Input the first number:");
testData[0] = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Input the second number:");
testData[1] = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Input the third number:");
testData[2] = Convert.ToInt32(Console.ReadLine());

foreach (int i in testData)
{
    //if (i > largestNumber)
    //{
    //    largestNumber = i;
    //}
    largestNumber = Math.Max(largestNumber, i);
}
Console.WriteLine($"The largest number is: {largestNumber}");

// 2.4.3

decimal xCoordinate = 0;
decimal yCoordinate = 0;

Console.WriteLine("Enter your X Coordinate value.");
xCoordinate = Convert.ToDecimal(Console.ReadLine());
Console.WriteLine("Enter your Y Coordinate value.");
yCoordinate = Convert.ToDecimal(Console.ReadLine());

if (xCoordinate > 0 && yCoordinate > 0)
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is in the First quadrant.)");
}
else if (xCoordinate < 0 && yCoordinate > 0)
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is in the Second quadrant.)");
}
else if (xCoordinate < 0 && yCoordinate < 0)
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is in the Third quadrant.)");
}
else if (xCoordinate > 0 && yCoordinate > 0)
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is in the Fouth quadrant.)");
}
else if (xCoordinate == 0 && yCoordinate > 0 || yCoordinate < 0)
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is on the Y axis.)");
}
else if (yCoordinate == 0 && xCoordinate > 0 || xCoordinate < 0)
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is on the X axis.)");
}
else
{
    Console.WriteLine($"The coordinate point ({xCoordinate}, {yCoordinate} is at the origin.)");
}