//Ask user for a number.
Console.WriteLine("Enter a number");
//Converts what user inputs and turns it into a varible.
int x = Convert.ToInt32(Console.ReadLine());
//Puts varible x into a equation that determins if its odd or even.
int y = x % 2;
//Y = 1 means that if anything modulate by x equals one its odd anything else is even.
if (y == 1)
//This shows in the console based on the equation if x is odd or Even
{
    Console.WriteLine("odd");
}
else
{
    Console.WriteLine("even");
}

