// See https://aka.ms/new-console-template for more information


//  Declare Variable - a storage space in memory for the time an application is running
/*
    Data types
    strings - Workds/numbers (Name, License  plate numbers) = "Amanda", "HelloWorld"
    int -  whole numbers | double/float - decimals 
    char -  One Character ('A' '7' "%")
*/
//Create the variable 
//Note: to have fewer lines of code you can create, declare and assign your variable in one string to save space in code. 
string fullName;

//  Allow user input and store in variable
Console.WriteLine("Enter your Full Name:");
fullName = Console.ReadLine();

//  Print contents of variable/user's input
Console.Write("Your Full Name Is: ");
Console.WriteLine(fullName);