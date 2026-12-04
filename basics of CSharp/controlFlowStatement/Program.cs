
// selection Statement Start 

//int age = 21;

// if :
//if (age >= 18)
//{
//      Console.WriteLine("Adult");
//}

//if else :
//if (num % 2 == 0)
//{
//    Console.WriteLine("Even Number ");
//}
//else
//{
//    Console.WriteLine("Odd number ");
//}

// If else Lader :
//int marks = 75;
//if (marks >= 90)
//{
//    Console.WriteLine("A Gread ");
//}
//else if (marks >= 75)
//{
//    Console.WriteLine("B Gread ");
//}
//else if (marks >= 50)
//{
//    Console.WriteLine("C Gread ");
//}
//else if (marks >= 35)
//{
//    Console.WriteLine("D Gread ");
//}
//else
//{
//    Console.WriteLine("Fail");
//}

//Nested if else :
//bool isLC = true;
//if (age  >= 18)
//{
//    if (isLC)
//    {
//        Console.WriteLine("You can Drive ");
//    }
//    else
//    {
//        Console.WriteLine("Need Licence");
//    }
//}
//else
//{
//    Console.WriteLine("You under age");
//}
//Console.WriteLine();


// Switch Statement :
//Console.Write("Enter company(TCS, Infosys, Deloitte) :");
//string company = Console.ReadLine().Trim().ToLower();

//Console.Write("Enter your Department: ");
//string Dpt = Console.ReadLine().Trim().ToLower();

//Console.WriteLine();

//switch (company)
//{
//    case "tcs":
//        Console.WriteLine("Company: TCS");
//        switch (Dpt)
//        {
//            case "developer":
//                Console.WriteLine("Department: Developer ");
//                break;

//            case "marketing":
//                Console.WriteLine("Department: Marketing ");
//                break;

//            case "hr":
//                Console.WriteLine("Department: HR ");
//                break;

//            default:
//                Console.WriteLine("Department: Unknown ");
//                break;

//        }
//        break;

//    case "infosys":
//        Console.WriteLine("Company: Infosys");
//        switch (Dpt)
//        {
//            case "developer":
//                Console.WriteLine("Department: Developer ");
//                break;

//            case "marketing":
//                Console.WriteLine("Department: Marketing ");
//                break;

//            case "hr":
//                Console.WriteLine("Department: HR ");
//                break;

//            default:
//                Console.WriteLine("Department: Unknown ");
//                break;
//        }
//        break;

//    case "deloitte":
//        Console.WriteLine("Company: Deloitte");
//        switch (Dpt)
//        {
//            case "developer":
//                Console.WriteLine("Department: Developer ");
//                break;

//            case "marketing":
//                Console.WriteLine("Department: Marketing ");
//                break;

//            case "hr":
//                Console.WriteLine("Department: HR ");
//                break;

//            default:
//                Console.WriteLine("Department: Unknown ");
//                break;

//        }
//        break;

//    default:
//        Console.WriteLine("Unknown Company");
//        break;
//}


// Looping Statement:

int i = 1;
//for Loop
Console.WriteLine("For Loop Example:");
for (i = 1; i <= 10; i++)
{
    Console.WriteLine(i + " * 2 = " + i * 2);
}
Console.WriteLine();

//while Loop
Console.WriteLine("While Loop Example:");
int j = 1;
while (j <= 10)
{
    Console.WriteLine(j + " * 2 = " + j * 2);
    j++;
}
Console.WriteLine();

//do while Loop
Console.WriteLine("Do While Example:");
int k = 1;
do
{
    Console.WriteLine(k + " * 2 = " + k * 2);
    k++;
} while (k <= 10);
Console.WriteLine();

//break statement
Console.WriteLine("Break Example:");
for ( i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        break;
    }
    Console.WriteLine(i);
}
Console.WriteLine();

// break statement will terminate the loop when i is equal to 5, so the output will be from 1 to 4 only.

//Continue statement
Console.WriteLine("Continue Example:");
for ( i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        continue;
    }
    Console.WriteLine(i);
}
Console.WriteLine();

//continue statement will skip the iteration when i is equal to 5, so the output will be from 1 to 10 excluding 5.

//Goto
Console.WriteLine("GoTo Example:");
int num = 2;
switch(num)
{
    case 1:
        Console.WriteLine("One");
        break;
    case 2:
        Console.WriteLine("Two");
        goto case 4;
        break;
    case 3:
        Console.WriteLine("Three");
        break;
    case 4:
        Console.WriteLine("Four");
        break;
}
Console.WriteLine();

// example 
