using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFirst
{
   class Program
    {
        static void greet(string name)
        {
            Console.WriteLine("Hello " + "Sir "+ name);
        }

        static void Main()
        {
            // Basic syntax of C# programming language
            //Console.WriteLine("Hello World");
            //System.Console.WriteLine("I am Abishek");

            //// Data types in C# programming language
            //int a = 23;
            //float b = 23.5F;
            //double c = 25.5D;
            //char ch = 'a';
            //string str = "Abishek";

            //Console.WriteLine("Integer is : " + a);
            //Console.WriteLine(b) ;
            //Console.WriteLine(c);
            //Console.WriteLine(ch);
            //Console.WriteLine(str) ;

            // Conversion of data types
            //string textAge = "-23";
            //int age = Convert.ToInt32(textAge);
            //Console.WriteLine("Age is : " + age);

            //bool value = true;
            //Console.WriteLine("Boolean is : " + value) ;


            // Operators
            //int age = 21;
            //age++;
            //Console.WriteLine("Age is : " + age);
            //age--;
            //Console.WriteLine("Age is : " + age);
            //age += 10;
            //Console.WriteLine("Age is : " + age);
            //age--;

            //age-=10;
            //age*= 2;
            //age /= 2;
            //Console.WriteLine("10 % 3 = "+ 10%3);
            ////Console.WriteLine("Age is : " + age);

            ////string s = "Abishek ";
            ////s += "Salaria";
            ////Console.WriteLine(s);

            //int a = 10, b = 3;
            //Console.WriteLine(a/b); 


            // var keyword is used to declare a variable without specifying its data type.
            // The data type is inferred from the value assigned to the variable.
            //var a = 10;
            //Console.WriteLine(a);

            //var b = 12.2;
            //Console.WriteLine(b) ;

            //var str = "Abishek";
            //Console.WriteLine(str);

            // const keyword is used to declare a constant variable
            // whose value cannot be changed after it is assigned.

            //const int a = 10;
            //a += 2;// This will cause a compile-time error because 'a' is a constant and cannot be modified after it has been assigned a value.
            //Console.WriteLine(a);

            //const string version= "1.0.0";
            //Console.WriteLine(version);

            // Exercise 1
            //int a = 11, b = 2;
            //int rem = a % b;
            //Console.WriteLine("Remainder is : " + rem);

            // Console I/P and O/P
            //Console.WriteLine("Enter your name : ");
            //string name= Console.ReadLine();
            //Console.WriteLine("Name is : " + name);

            // use Write instead of WriteLine to print on the same line
            //Console.WriteLine("Abishek");
            //Console.WriteLine("Salaria");

            //Console.Write("Abishek ");
            //Console.Write("Salaria");

            //string age;
            //Console.Write("Enter your age : ");
            //age = Console.ReadLine();
            ////Console.WriteLine("Age is : "+ age);
            //string name;
            //Console.Write("Enter your name: ");
            //name = Console.ReadLine();
            //Console.WriteLine("Your name is : " + name + " and your age is : " + age);

            //// > , < , >=, <=, ==, !=

            //// if else statements
            //if (age =="18")
            //{
            //    Console.WriteLine("You are 18");
            //}
            //else
            //{
            //    Console.WriteLine("You are not 18");
            //}


            // Exercise 2
            //Console.Write("Enter the first number : ");
            //string n1 = Console.ReadLine();

            //Console.Write("Enter the second number : ");
            //string n2= Console.ReadLine();

            //int num1= Convert.ToInt32(n1);
            //int num2 = Convert.ToInt32(n2);
            //int ans = num1 * num2;
            //Console.Write("Value of " + num1 + " * " + num2 + " is : " + ans);

            // Switch case
            // Console.Write("Enter the number of day of week : ");
            //int day = Convert.ToInt32(Console.ReadLine());

            //switch (day) {
            //    case 1: Console.WriteLine("Monday");
            //        break;

            //    case 2:
            //        Console.WriteLine("Tuesday");
            //        break;

            //    case 3: Console.WriteLine("Wednesday");
            //        break;

            //    case 4:
            //        Console.WriteLine("Thursday");
            //        break;

            //    case 5:
            //        Console.WriteLine("Friday");
            //        break;

            //     case 6:
            //        Console.WriteLine("Saturday");
            //        break;

            //    case 7:
            //        Console.WriteLine("Sunday");
            //        break;

            //    default:
            //        Console.WriteLine("Invalid input");
            //        break;
            //}


            // for loop
            //Console.WriteLine("How many times you want to say hi ? ");
            //int n= Convert.ToInt32(Console.ReadLine());

            //for (int i=1; i<=n; i++)
            //{
            //    Console.Write("Hi");
            //    Console.Write(" ");
            //}

            // while loop
            //int i = 0;

            //while(i<5)
            //{
            //    Console.Write(i++);
            //    Console.Write(" ");
            //}

            //Console.WriteLine("Guess the value of 10*10 ? ");
            //int ans = Convert.ToInt32(Console.ReadLine());

            //while(ans!=100)
            //{
            //    Console.WriteLine("OOPS Wrong answer, try again ! ");
            //    ans = Convert.ToInt32(Console.ReadLine());

            //}
            //Console.WriteLine("U guessed correctly");

            // ternary operator
            //Console.WriteLine("Enter your age");
            //int age= Convert.ToInt32(Console.ReadLine());

            //string result = (age >= 18) ? "You are an adult" : "You are a minor";
            //Console.WriteLine(result);

            // Exercise 3
            //Console.WriteLine("Enter the number whose table you want to be printed");
            //int num = Convert.ToInt32(Console.ReadLine());

            //for (int i=1; i<=10; i++)
            //{
            //    Console.WriteLine(num + " * "+ i+ " = "+ num*i);

            //}

            // Array
            //int[] arr = new int[3];
            //arr[0] = 10;
            //arr[1] = 20;
            //arr[2] = 30;

            //for (int i=0; i<3; i++)
            //{
            //    Console.Write(arr[i]);
            //    Console.Write(" ");
            //}

            //Console.WriteLine("Enter the size of the array you want : ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] arr = new int[n];

            //Console.WriteLine("Enter the array values one by one : ");
            //for (int i=0; i<n; i++)
            //{
            //    arr[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("Array values are : ");
            //for (int i=0; i<arr.Length; i++) {
            //    Console.Write(arr[i]);
            //    Console.Write(" ");
            //}

            //Console.WriteLine("Enter the angles of a triangle : ");
            //int[] angles = new int[3];

            //for (int i=0; i<3; i++)
            //{
            //    Console.Write("Angle " + (i + 1) + " : ");
            //    angles[i]= Convert.ToInt32( Console.ReadLine() );
            //}

            //int sum = 0;
            //for (int i = 0; i < 3; i++)
            //{
            //    sum += angles[i];
            //}

            //string valid = (sum == 180) ? "The triangle is valid" : "The triangle is not valid";
            //Console.WriteLine(valid);


            // Functions
            greet("Abishek");






        }
    }
}
