// See https://aka.ms/new-console-template for more information
//If statements (==) this means what is on the left is equilvalent to what's on the right < > <= => !=

using System.ComponentModel.Design;

Console.WriteLine("Enter Number of Apples: ");
int numOfApples = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter Number of Oranges: ");
int numOfOranges  = Convert.ToInt32(Console.ReadLine());

if (numOfApples > numOfOranges)
{
    Console.WriteLine("You have more apples");
}
else if (numOfApples > numOfOranges)
{
    Console.WriteLine("You have more oranges");
}
else if (numOfApples == numOfOranges)
{
    Console.WriteLine("You have the same amount of Apples and Oranges");
}
else
{
    Console.WriteLine("You don't have enough, Too bad!");
}
 