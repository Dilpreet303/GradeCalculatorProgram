using System;

namespace GradeCalculatorApp
{
    // --- Class Definition ---
    class Student
    {
        // Function to calculate average
        public double CalculateAverage(double maths, double physics, double chemistry, double compSci)
        {
            return (maths + physics + chemistry + compSci) / 4;
        }

        // Function to determine grade
        public char FindGrade(double average)
        {
            if (average >= 80)
                return 'A';
            else if (average >= 70)
                return 'B';
            else if (average >= 60)
                return 'C';
            else if (average >= 50)
                return 'D';
            else
                return 'F';
        }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                // --- Variable Declarations ---
                double maths, physics, chemistry, compSci;
                double average;
                char grade;

                // --- Object Creation ---
                Student student = new Student();

                // --- User Input ---
                Console.Write("Enter marks for Maths (out of 100): ");
                maths = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter marks for Physics (out of 100): ");
                physics = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter marks for Chemistry (out of 100): ");
                chemistry = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter marks for Computer Science (out of 100): ");
                compSci = Convert.ToDouble(Console.ReadLine());

                // --- Function Calls ---
                average = student.CalculateAverage(maths, physics, chemistry, compSci);
                grade = student.FindGrade(average);

                // --- Switch Statement for Remarks ---
                switch (grade)
                {
                    case 'A':
                        Console.WriteLine($"Excellent! Your grade is {grade}");
                        break;
                    case 'B':
                        Console.WriteLine($"Good! Your grade is {grade}");
                        break;
                    case 'C':
                        Console.WriteLine($"Satisfactory. Your grade is {grade}");
                        break;
                    case 'D':
                        Console.WriteLine($"Pass. Your grade is {grade}");
                        break;
                    case 'F':
                        Console.WriteLine($"Fail. Your grade is {grade}");
                        break;
                }

                Console.WriteLine($"\nAverage Marks: {average}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter numeric values only!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            Console.WriteLine("\nProgram execution completed successfully.");
        }
    }
}

