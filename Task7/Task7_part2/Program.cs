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

            Console.Write("Аты-жөні: ");
            students[i].FullName = Console.ReadLine() ?? "";

            Console.Write("Топ нөмірі: ");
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

        Console.WriteLine("\nБастапқы кесте:");
        PrintTable(students);

        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (string.Compare(students[j].GroupNumber, students[j + 1].GroupNumber, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    STUDENT temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("\nТоп нөмірі бойынша сұрыпталған кесте:");
        PrintTable(students);

        Console.WriteLine("\nКем дегенде бір 2 бағасы бар студенттер:");
        bool found = false;
        for (int i = 0; i < students.Length; i++)
        {
            bool hasTwo = false;
            for (int j = 0; j < students[i].Grades.Length; j++)
            {
                if (students[i].Grades[j] == 2)
                {
                    hasTwo = true;
                    break;
                }
            }

            if (hasTwo)
            {
                Console.WriteLine($"{students[i].FullName} — {students[i].GroupNumber}");
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("табылмады");
        }
    }

    static void PrintTable(STUDENT[] students)
    {
        Console.WriteLine($"{"№",-3} | {"Аты-жөні",-25} | {"Топ",-12} | {"Бағалар",-20}");
        Console.WriteLine(new string('-', 70));

        for (int i = 0; i < students.Length; i++)
        {
            string gradesText = string.Join(" ", students[i].Grades);
            Console.WriteLine($"{i + 1,-3} | {students[i].FullName,-25} | {students[i].GroupNumber,-12} | {gradesText,-20}");
        }
    }
}