// See https://aka.ms/new-console-template for more information


//Variable Declariations and Types

// Create a data input form for our user - Name, Age, Gender and Salary 
string fullName = string.Empty;
int age = 0;
double salary = 0;
char gender = char.MinValue;
bool working = false;

//After declaring variables, prompt user to input and store the input in the variable

//Prompt user for input
Console.Write("Please Enter Your Name: ");
fullName = Console.ReadLine();

Console.Write("Please Enter Your Age: ");
age = Convert.ToInt32(Console.ReadLine());

Console.Write("Please Enter Your Salary: ");
salary = Convert.ToDouble(Console.ReadLine());

Console.Write("Please Enter Your Gender (M or F): ");
gender = Convert.ToChar(Console.ReadLine());


Console.Write("Are you working? (true or false): ");
working = Convert.ToBoolean(Console.ReadLine());

//Print information Back To The User
Console.WriteLine("Your Name is: " + fullName ); 
Console.WriteLine("Your Age is: {0}", age);    
Console.WriteLine($"Your Salary is: {salary}");
Console.WriteLine($"Your Gender is: {gender}");
Console.WriteLine($"You're Employed:{working}");