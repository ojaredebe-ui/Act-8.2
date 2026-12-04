using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        Dictionary<int, string[]> students = new Dictionary<int, string[]>();

        students.Add(101, new string[] { "Jose Marie Chou", "Solano", "N/A" });
        students.Add(102, new string[] { "Marites Alcantara", "Bayombong", "09273744546" });
        students.Add(103, new string[] { "Pepito Montalban", "Aritao", "09184476548" });

        Console.WriteLine("Welcome to my HASHTABLE Program");

        string answer = "Y";

        while (answer.ToUpper() == "Y")
        {

            Console.WriteLine("\nHere are the available records:");
            Console.WriteLine("Student ID");
            foreach (int id in students.Keys)
            {
                Console.WriteLine(id);
            }

            Console.Write("\nEnter look up id: ");
            string input = Console.ReadLine();
            int searchId;


            if (int.TryParse(input, out searchId))
            {
                if (students.ContainsKey(searchId))
                {
                    string[] info = students[searchId];

                    Console.WriteLine("\nHere is the detailed information:");
                    Console.WriteLine("Student ID:  " + searchId);
                    Console.WriteLine("Name:   " + info[0]);
                    Console.WriteLine("Address:  " + info[1]);
                    Console.WriteLine("Contact no:  " + info[2]);
                }
                else
                {
                    Console.WriteLine("\nRecord is not existing!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Please enter a number.");
            }

            Console.Write("\nWould you like to search another record? [Y/N]: ");
            answer = Console.ReadLine();
        }

        Console.WriteLine("\nThank you for using the program!");
    }
}