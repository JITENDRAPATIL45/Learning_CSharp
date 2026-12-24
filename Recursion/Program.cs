void fun(int n)
{
    if (n > 0)
    {
        fun(n - 1);
        Console.WriteLine(n);
    }
}

fun(3);
