using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace omri_goldin
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                targil1();
            }


            static void targil1()
            {
                Console.WriteLine("Enter a number");
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the second number");
                int b = int.Parse(Console.ReadLine());
                int max = Math.Max(a, b);
                int min = Math.Min(a, b);
                Console.WriteLine("The largest number is:" + max);
                Console.WriteLine("The smallest number is:" + min);
            }


            static void targil2()
            {
                Console.WriteLine("enter number1:");
                int x = int.Parse(Console.ReadLine());
                Console.WriteLine("enter number2:");
                int y = int.Parse(Console.ReadLine());
                Console.WriteLine("enter number3:");
                int z = int.Parse(Console.ReadLine());
                Console.WriteLine("enter number4:");
                int w = int.Parse(Console.ReadLine());
                int num = Math.Max(Math.Max(x, y), Math.Max(z, w));
                Console.WriteLine($"The largest number is {num}");
            
        }
            static void targil3()
            {
            Console.WriteLine("enter 3 grades:");
            int grade1 = int.Parse(Console.ReadLine());
            int grade2 = int.Parse(Console.ReadLine());
            int grade3 = int.Parse(Console.ReadLine());
            int finalGrade = (grade1 + grade2 + grade3) / 3;
            Console.WriteLine("the final grade is: " + finalGrade);










        }
            static void targil4()
            {
            Console.WriteLine("enter 3 digit number:");
            int num = int.Parse(Console.ReadLine());
            int a = num / 100;       
            int b = (num / 10) % 10; 
            int c = num % 10;
            int sum = a + b + c;
            Console.WriteLine("the final number is : " + sum);







        }
            static void targil5()
            {
            Console.WriteLine("enter num1 :");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("enter num2 :");
            int y = int.Parse(Console.ReadLine());
            int sum = Math.Max(x, y);
            int sum1 = Math.Min(x, y);
            int sum2 = sum * sum;
            Console.WriteLine($"the biggest number in holding is: {sum2}");
            Console.WriteLine($"the lowst number is: {sum1}");





        }
        static void targil6()
        {
            Console.WriteLine("Enter the value of a:");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter the value of b:");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter the value of c:");
            double c = double.Parse(Console.ReadLine());
            double answer1 = (-b + Math.Sqrt(b * b - 4 * a * c)) / (2 * a);
            double answer2 = (-b - Math.Sqrt(b * b - 4 * a * c)) / (2 * a);
            Console.WriteLine("The first solution is = " + answer1);
            Console.WriteLine("The second solution is = " + answer2);





        }
        static void targil7()
            {
                Random random = new Random();
                int moat = random.Next(1, 10);
                int asrot = random.Next(0, 10);
                int acadot = random.Next(0, 10);
                int num = moat * 100 + asrot * 10 + acadot;
                Console.WriteLine(num);






            }
            static void targil8()
            {
                Random random = new Random();
                int day = random.Next(1, 31);
                int month = random.Next(1, 13);
                int year = random.Next(1, 2027);
                Console.WriteLine($"{day}/{month}/{year}");




            }
            static void targil9()
            {
                Console.WriteLine("enter lowst number");
                int x = int.Parse(Console.ReadLine());
                Console.WriteLine("enter high number");
                int y = int.Parse(Console.ReadLine());
                Random random = new Random();
                int NUM = random.Next(x, y);
                Console.WriteLine($"the random number is {NUM}");





            }
        }
    }











