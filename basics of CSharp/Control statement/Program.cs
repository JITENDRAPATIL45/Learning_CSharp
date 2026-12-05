
int num1 = 10;
int num2 = 10;

//IF Else Statement
Console.WriteLine("If else statement: ");
if (num1 > num2)
{
    Console.WriteLine(num1 + " is Greter then " + num2);
}
else 
{
    Console.WriteLine(num1 + " is less then " + num2);
}
Console.WriteLine();

//Else If Statement
Console.WriteLine("else if statement: ");
if (num1 > num2)
{
    Console.WriteLine(num1 + " is Greter then " + num2);
}
else if (num1 == num2)
{
    Console.WriteLine(num1 + " and " + num2 + " is Equal");
}
else
{
    Console.WriteLine(num1 + " is less then " + num2);
}
Console.WriteLine();

//For loop 
Console.WriteLine("For Loop: ");
for (int i = 1; i <= num1; i++)
{
    Console.WriteLine(i);
}
Console.WriteLine();

//While Loop
int n = 1;
Console.WriteLine("While Loop:");
while (n <= 10)
{
    Console.WriteLine(n);
    n++;
}
Console.WriteLine();

//DO While Loop
int d = 1;
Console.WriteLine("Do While Loop:");
do
{
    Console.WriteLine(d);
    d++;
} while (d <= 10);
Console.WriteLine();


//Table 
Console.Write("Enter number: ");
int x = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(x + " * " + i + " = " + x * i);
}


//Task
Console.WriteLine() ;
int num = Convert.ToInt32(Console.ReadLine());
if  (num % 2 == 0)
{
    if (num >= 2 && num <= 5)
    {
        Console.WriteLine("Wierd");
    }
    else if (num >= 6 && num <= 20)
    {
        Console.WriteLine("Not Wierd");
    }
    else if (num >= 20)
    {
        Console.WriteLine("Wierd");
    }
}
else
{
    Console.WriteLine("Not Wierd");
}