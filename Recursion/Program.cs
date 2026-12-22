void fun(int n)
{
    if (n > 0) 
    {
        Console.WriteLine(n);
        fun(n - 1);
    }
}

void fun1(int n)
{
    if (n > 0)
    {
        fun(n - 1);
        Console.Write(n);
        
    }
}

fun(3);

Console.WriteLine();

fun1(3);