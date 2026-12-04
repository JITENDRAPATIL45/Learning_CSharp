
Console.WriteLine("Built in Functions :");

String str = "Hello World";
Console.WriteLine(str);

Console.WriteLine(str.ToUpper());
Console.WriteLine(str.ToLower());
Console.WriteLine();

// Userdefine Function
Console.WriteLine("Userdefine Function : ");
Console.WriteLine();

//parameterized with return method
Console.WriteLine("parameterized with return method: ");
int Addnum(int a, int b)
{
    return a + b;
}
int result = Addnum(10, 20);
Console.WriteLine("Addition : " + result);
Console.WriteLine();

// parameterized with no return method
Console.WriteLine("parameterized with no return method: ");
void Add(int n1, int n2)
{
    Console.WriteLine("Addition of " + n1 + " and " + n2 + " is : " + (n1 + n2));
}
Add(15, 2);
Console.WriteLine();

//non parameterized no return method
Console.WriteLine("no parameterized with no return method: ");
void GetSum()
{
    Console.WriteLine("Sum : " + (10 + 20));
}
GetSum();
Console.WriteLine();

//non parameterized with return method
Console.WriteLine("parameterized with no return method: ");
int GetSum1()
{
    return (10 + 20);
}
Console.WriteLine("Sum1 : " + GetSum1());
Console.WriteLine();

//Call by Value
Console.WriteLine("Call by Value : ");
void AddValue(int a, int b)
{
    a = a + 10;
    b = b + 10;
    Console.WriteLine("Inside Call by Value : a = " + a + ", b = " + b);
}

int a = 10;
int b = 20;
Console.WriteLine("Before Call by Value : a = " + a + ", b = " + b);
AddValue(a, b);
Console.WriteLine("After Call by Value : a = " + a + ", b = " + b);
Console.WriteLine();