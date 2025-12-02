using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Declare variables
            double weight, height, bmi;

            // 2. Header
            Console.WriteLine("---------------------------------");
            Console.WriteLine("      BMI Calculator System      ");
            Console.WriteLine("---------------------------------");

            // 3. Input
            Console.Write("Enter your weight (kg): ");
            weight = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter your height (cm): ");
            height = Convert.ToDouble(Console.ReadLine());

            // 4. Calculate
            double heightInMeters = height / 100.0;
            bmi = weight / (heightInMeters * heightInMeters);

            // 5. Output
            Console.WriteLine();
            Console.WriteLine("Your BMI is: " + bmi.ToString("F2")); // F2 = 2 decimal places

            // 6. Interpret
            Console.Write("Interpretation: ");
            if (bmi < 18.5)
            {
                Console.WriteLine("Underweight");
            }
            else if (bmi >= 18.5 && bmi <= 24.9)
            {
                Console.WriteLine("Normal weight");
            }
            else if (bmi >= 25.0 && bmi <= 29.9)
            {
                Console.WriteLine("Overweight");
            }
            else
            {
                Console.WriteLine("Obese");
            }

            Console.WriteLine("---------------------------------");

            // รอรับค่าเพื่อไม่ให้หน้าจอปิดทันที
            Console.ReadLine();
        }
    }
}