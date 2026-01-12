using System;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ass3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1:Write a program that allows the user to enter a number then print it.
            //Console.Write("Enter a number: ");
            //string number = Console.ReadLine()?? "0"; 
            //bool isparsed = int.TryParse(number, out int result);
            //if (!isparsed)
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid number.");
            //    return;
            //}else
            //{
            //    Console.WriteLine($"You entered: {result}");
            //}

            #endregion
            #region 2 Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen
            //Console.Write("Enter a number: ");
            //int number2=int.TryParse(Console.ReadLine(), out int result2) ? result2:0 ;
            // When the string contains non-numeric characters, the TryParse method will return false, indicating that the conversion was unsuccessful. The program will then display an error message prompting the user to enter a valid number.
            #endregion
            #region 3.Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen
            // double num1= 5.5;
            // double num2= 2.2;
            // double sum = num1 + num2;
            //Console.WriteLine($"The sum of {num1} and {num2} is: {sum}");
            #endregion
            #region 4.Write C# program that Extract a substring from a given string.
            //string str = "Hello, welcome to the world of C# programming.";
            //string substring = str.Substring(7, 7); // Extracting "welcome"
            //Console.WriteLine($"Extracted substring: {substring}");
            #endregion
            #region 5.Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen
            //int a = 10;
            //int c = 5;
            //a = c; // Assigning value of c to a and now a=5  
            //c = 20; // Modifying c but now a will remain 5 and c=20
            #endregion
            #region 6.Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
            //int[] arr1 = { 1, 2, 3 };
            //int[] arr2 = { 4, 5 };
            //arr2= arr1; // arr2 references the same array as arr1
            //arr2[0] = 10; // Modifying arr2 also affects arr1
            //Console.WriteLine($"arr1[0]: {arr1[0]}"); // Output: arr1[0]: 10
            #endregion
            #region 7.Write C# program that take two string variables and print them as one variable 
            //string str1 = "Hello, " ,str2="world !";
            ////  combine the two strings
            //string combined = string.Format("{0}{1}", str1, str2);
            //Console.WriteLine(combined);
            //// using interpolation
            //string combined2 = $"{str1}{str2}";
            //Console.WriteLine(combined2);
            //// using concat method
            //string combined3 = string.Concat(str1, str2);
            //Console.WriteLine(combined3);

            #endregion
            #region 8 Write a program that calculates the simple interest given the principal amount, rate of interest, and time. Note: The formula for simple interest is Interest = (principal * rate * time) / 100.
            //Console.Write("Enter the principal amount: ");
            //double principal = double.Parse(Console.ReadLine() ?? "0");
            //Console.Write("Enter the rate of interest: ");
            //double rate = double.Parse(Console.ReadLine() ?? "0");
            //Console.Write("Enter the time in years: ");
            //double time = double.Parse(Console.ReadLine() ?? "0");
            //double interest = (principal * rate * time) / 100;
            //Console.WriteLine($"The simple interest is: {interest}");


            #endregion
            #region 9.Write a program that calculates the Body Mass Index (BMI) given a person's weight in kilograms and height in meters. Note: The formula for BMI is BMI = (Weight) / (Height * Height)
            //float ishight , isweight;
            //do
            //{
            //    Console.Write("Enter weight in kilograms: ");

            //}
            //while (!float.TryParse(Console.ReadLine(), out isweight));

            //do
            //{
            //   Console.Write("Enter height in meters: ");

            //}
            //while (!float.TryParse(Console.ReadLine(), out  ishight));
            //double bmi = Convert.ToDouble(isweight) /( (Convert.ToDouble(ishight) * Convert.ToDouble(ishight)));

            #endregion
            #region 10.Write a program that uses the ternary operator to check if the temperature is too hot, too cold, or just good. Assign the result in a variable then display the result. 
            //Note:
            //a.that below 10 degrees is "Just Cold"
            //b.above 30 degrees is "Just Hot"
            //c.anything else is "Just Good"
            //Console.Write("Enter the temperature in degrees Celsius: ");
            //float temperature= float.TryParse(Console.ReadLine(), out float temp) ? temp : 0;
            //string result = (temperature < 10) ? "Just Cold" :(temperature > 30) ? "Just Hot" : "Just Good";
            //Console.WriteLine($"The temperature is: {result}");
            #endregion
            #region 11.Write a program that takes the date from the user and displays it in various formats using string interpolation.
            //Ex:
            //Today’s date : 20 , 11 , 2001
            //Today's date : 20 / 11 / 2001
            //Today's date : 20 – 11 – 2001
            //Console.Write("Enter what is today is in this format mm-dd-yyyy: ");
            //DateTime.TryParse(Console.ReadLine(), out DateTime today);
            //Console.WriteLine($"Today's date is :{today.Day} , {today.Month},{today.Year}");
            //Console.WriteLine($"Today's date is :{today.Day} / {today.Month}/{today.Year}");
            //Console.WriteLine($"Today's date is :{today.Day} - {today.Month}-{today.Year}");

            #endregion
            #region 12.Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no.
            //Example(1)
            //Input: 12
            //Output: Yes
            //Example(2)
            //Input: 9
            //Output: No
            //int num;
            //do
            //{
            //    Console.Write("Enter the number ");
            //}while (!int.TryParse(Console.ReadLine(),out num));
            //if(num% 3 == 0 && num % 4 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}
            #endregion
            #region 13- Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive.
            // Example(1)
            //Input: -5
            //Output: negative
            //Example(2)
            //Input: 10
            //Output: positive
            //int number;
            //do
            //{
            //    Console.Write("Enter the number ");
            //} while (!int.TryParse(Console.ReadLine(), out number));
            //if (number < 0)
            //{
            //    Console.WriteLine("negative");
            //}
            //else
            //{
            //    Console.WriteLine("positive");
            //}

            #endregion
            #region 14-Write a program that takes 3 integers from the user then prints the max element and the min element.
            //Example(1)
            //Input: 7,8,5
            //Output:
            //max element = 8
            //min element = 5
            //Example(2)
            //Input: 3 6 9
            //Outputs:
            //Max element = 9
            //Min element = 3

            //int[] arr;
            //arr = new int[3];
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write($"Enter number {i + 1}: ");
            //    while (!int.TryParse(Console.ReadLine(), out arr[i]))
            //    {
            //        Console.Write("Invalid input. Please enter a valid integer: ");
            //    }
            //}

            //int max = arr[0];
            //int min = arr[0];

            //for (int j = 0; j < arr.Length; j++)
            //{

            //    if (arr[j] > max )
            //    {
            //        max = arr[j];

            //    }
            //    if (arr[j] < min )
            //    {
            //        min = arr[j];

            //    }


            //}
            //Console.WriteLine($"Max element = {max}");
            //Console.WriteLine($"Min element = {min}");


            #endregion
            #region 15- Write a program that allows the user to insert an integer number then check If a number is even or odd.
            //int number;
            //do
            //{
            //    Console.Write("Enter the number ");
            //} while (!int.TryParse(Console.ReadLine(), out number));
            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("even");
            //}
            //else
            //{
            //    Console.WriteLine("odd");
            //}
            #endregion

            #region 16- Write a program that takes character from the user then if it is a vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).
            //Example(1)
            //Input: O
            //Output: vowel
            //Example(2)
            //Input: b
            //Output: Consonant
            //string[] vowel = { "a", "e", "i", "o", "u", "A", "E", "I", "O", "U" };
            //Console.Write("Enter a character: ");
            //string ch = Console.ReadLine() ?? " ";

            //if (vowel.Contains(ch))
            //{
            //    Console.WriteLine("Vowel");
            //}
            //else
            //{
            //    Console.WriteLine("Consonant");
            //}
            //char ch;
            //ch = Console.ReadLine()![0];
            //switch(ch)   {
            //    case 'a':
            //    case 'e':
            //    case 'i':
            //    case 'o':
            //    case 'u':
            //    case 'A':
            //    case 'E':
            //    case 'I':
            //    case 'O':
            //    case 'U':
            //        Console.WriteLine("Vowel");
            //        break;
            //    default:
            //        Console.WriteLine("Consonant");
            //        break;
            //}

            #endregion

            #region 17 Write a program to input the month number and print the number of days in that month.
            //Example
            //Input: Month Number: 1
            //Output: Days in Month: 31
            //  int monthNumber;
            //do
            //{
            //    Console.WriteLine("Enter the month");
            //} while (!int.TryParse(Console.ReadLine(), out monthNumber) || monthNumber < 1 || monthNumber > 12);
            //switch (monthNumber)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        Console.WriteLine("Days in Month: 31");
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        Console.WriteLine("Days in Month: 30");
            //        break;
            //    case 2:
            //        Console.WriteLine("Days in Month: 28 or 29");
            //        break;
            //}
            #endregion

        }
    }
}