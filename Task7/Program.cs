using System;

struct STUDENT
{
    public string FullName;
    public string GroupNumber;
    public int[] Grades;
}

class Program
{
    static void Main()
    {
        STUDENT[] students = new STUDENT[5];

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"--- {i + 1}-студент ---");

            if (i == 0)
            {
                Console.Write("Аты-жөні (мысалы, Чингисхан Дархан): ");
            }
            else
            {
                Console.Write("Аты-жөні: ");
            }
            students[i].FullName = Console.ReadLine() ?? "";

            if (i == 0)
            {
                Console.Write("Топ нөмірі (мысалы, ИСк 25-2а): ");
            }
            else
            {
                Console.Write("Топ нөмірі: ");
            }
            students[i].GroupNumber = Console.ReadLine() ?? "";

            students[i].Grades = new int[5];
            for (int j = 0; j < 5; j++)
            {
                int grade;
                Console.Write($"  {j + 1}-баға: ");
                while (!int.TryParse(Console.ReadLine(), out grade))
                {
                    Console.Write($"  Сан енгізіңіз ({j + 1}-баға): ");
                }
                students[i].Grades[j] = grade;
            }
        }

        Console.WriteLine("\nКесте:");
        Console.WriteLine($"{"№",-3} | {"Аты-жөні",-25} | {"Топ",-12} | {"Бағалар",-20}");
        Console.WriteLine(new string('-', 70));

        for (int i = 0; i < students.Length; i++)
        {
            string gradesText = string.Join(" ", students[i].Grades);
            Console.WriteLine($"{i + 1,-3} | {students[i].FullName,-25} | {students[i].GroupNumber,-12} | {gradesText,-20}");
        }
    }
}