using System;
using TitanicMVC.Controllers;
using TitanicMVC.Models;

namespace TitanicMVC.Views
{
    public class ConsoleView
    {
        private PassengerController controller;

        public ConsoleView(PassengerController controller)
        {
            this.controller = controller;
        }

        private void DisplayFirstNPassengers(int n)
        {
            int count = Math.Min(n, controller.PassengersLength());
            for (int i = 0; i < count; i++)
            {
                var p = controller.GetPassengerByIndex(i);
                Console.WriteLine($"{p.PassengerId}, {p.Name}, Age:{p.Age}, Fare:{p.Fare}, Survived:{p.Survived}");
            }
        }

        public void ShowMenu()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("1.Load Data 2.Linear Search 3.Binary Search 4.Sort Age 5.Sort Fare 6.Sort Survival 7.Rect Array 8.Jagged Array 9.Survival Frequency 0.Exit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Enter file path:");
                        string path = Console.ReadLine();
                        controller.LoadData(path);
                        Console.WriteLine("Data loaded");
                        break;
                    case "2":
                        Console.WriteLine("Enter passenger full name (case insensitive, include quotes if in CSV):");
                        string name = Console.ReadLine();
                        var p1 = controller.SearchByName(name);
                        Console.WriteLine(p1 != null ? $"{p1.PassengerId}, {p1.Name}, Age:{p1.Age}, Survived:{p1.Survived}" : "Not found");
                        break;
                    case "3":
                        Console.WriteLine("Enter passenger ID:");
                        int.TryParse(Console.ReadLine(), out int id);
                        var p2 = controller.SearchById(id);
                        Console.WriteLine(p2 != null ? $"{p2.PassengerId}, {p2.Name}, Age:{p2.Age}, Survived:{p2.Survived}" : "Not found");
                        break;
                    case "4":
                        controller.SortByAge();
                        Console.WriteLine("Sorted by Age (first 10 shown):");
                        DisplayFirstNPassengers(10);
                        break;
                    case "5":
                        controller.SortByFare();
                        Console.WriteLine("Sorted by Fare (first 10 shown):");
                        DisplayFirstNPassengers(10);
                        break;
                    case "6":
                        controller.SortBySurvival();
                        Console.WriteLine("Sorted by Survival (first 10 shown):");
                        DisplayFirstNPassengers(10);
                        break;
                    case "7":
                        var rec = controller.GetRectangularArray();
                        for (int i = 0; i < rec.GetLength(0); i++)
                        {
                            for (int j = 0; j < rec.GetLength(1); j++) Console.Write(rec[i, j] + " ");
                            Console.WriteLine();
                        }
                        break;
                    case "8":
                        var jag = controller.GetJaggedArray();
                        foreach (var row in jag)
                        {
                            foreach (var val in row) Console.Write(val + " ");
                            Console.WriteLine();
                        }
                        break;
                    case "9":
                        var freqArray = controller.GetSurvivalFrequencyArray();
                        Console.WriteLine("Class\tMale\tFemale");
                        for (int i = 0; i < 3; i++)
                            Console.WriteLine($"{i + 1}\t{freqArray[i, 0]}\t{freqArray[i, 1]}");
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
