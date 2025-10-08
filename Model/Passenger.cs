using System;
using System.IO;

namespace TitanicMVC.Models
{
    public class Passenger
    {
        public int PassengerId { get; set; }
        public bool Survived { get; set; }
        public int Pclass { get; set; }
        public string Name { get; set; }
        public string Sex { get; set; }
        public int Age { get; set; }
        public double Fare { get; set; }

        public Passenger(int id, bool survived, int pclass, string name, string sex, int age, double fare)
        {
            PassengerId = id;
            Survived = survived;
            Pclass = pclass;
            Name = name;
            Sex = sex;
            Age = age;
            Fare = fare;
        }
    }

    public class PassengerModel
    {
        public Passenger[] PassengersArray { get; set; } = new Passenger[0];

        public void LoadFromCsv(string path)
        {
            if (!File.Exists(path)) return;
            var lines = File.ReadAllLines(path);
            PassengersArray = new Passenger[lines.Length - 1];
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = SplitCsvLine(lines[i]);
                int.TryParse(parts[0], out int id);
                bool survived = parts[1] == "1";
                int.TryParse(parts[2], out int pclass);
                string name = parts[3];
                string sex = parts[4];
                int.TryParse(parts[5], out int age);
                double.TryParse(parts[6], out double fare);
                PassengersArray[i - 1] = new Passenger(id, survived, pclass, name, sex, age, fare);
            }
        }

        private string[] SplitCsvLine(string line)
        {
            var result = new System.Collections.Generic.List<string>();
            bool inQuotes = false;
            string current = "";
            foreach (char c in line)
            {
                if (c == '\"') { inQuotes = !inQuotes; continue; }
                if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else current += c;
            }
            result.Add(current);
            return result.ToArray();
        }

        public Passenger LinearSearchByName(string name)
        {
            for (int i = 0; i < PassengersArray.Length; i++)
                if (PassengersArray[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return PassengersArray[i];
            return null;
        }

        public Passenger BinarySearchById(int id)
        {
            BubbleSortById();
            int left = 0, right = PassengersArray.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (PassengersArray[mid].PassengerId == id) return PassengersArray[mid];
                if (PassengersArray[mid].PassengerId < id) left = mid + 1;
                else right = mid - 1;
            }
            return null;
        }

        public void BubbleSortById()
        {
            int n = PassengersArray.Length;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (PassengersArray[j].PassengerId > PassengersArray[j + 1].PassengerId)
                    {
                        var temp = PassengersArray[j];
                        PassengersArray[j] = PassengersArray[j + 1];
                        PassengersArray[j + 1] = temp;
                    }
        }

        public void BubbleSortByAge()
        {
            int n = PassengersArray.Length;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (PassengersArray[j].Age > PassengersArray[j + 1].Age)
                    {
                        var temp = PassengersArray[j];
                        PassengersArray[j] = PassengersArray[j + 1];
                        PassengersArray[j + 1] = temp;
                    }
        }

        public void BubbleSortByFare()
        {
            int n = PassengersArray.Length;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (PassengersArray[j].Fare > PassengersArray[j + 1].Fare)
                    {
                        var temp = PassengersArray[j];
                        PassengersArray[j] = PassengersArray[j + 1];
                        PassengersArray[j + 1] = temp;
                    }
        }

        public void BubbleSortBySurvival()
        {
            int n = PassengersArray.Length;
            for (int i = 0; i < n - 1; i++)
                for (int j = 0; j < n - i - 1; j++)
                    if (!PassengersArray[j].Survived && PassengersArray[j + 1].Survived)
                    {
                        var temp = PassengersArray[j];
                        PassengersArray[j] = PassengersArray[j + 1];
                        PassengersArray[j + 1] = temp;
                    }
        }

        public int[,] GetRectangularArray()
        {
            int[,] arr = new int[PassengersArray.Length, 4];
            for (int i = 0; i < PassengersArray.Length; i++)
            {
                arr[i, 0] = PassengersArray[i].PassengerId;
                arr[i, 1] = PassengersArray[i].Survived ? 1 : 0;
                arr[i, 2] = PassengersArray[i].Pclass;
                arr[i, 3] = PassengersArray[i].Age;
            }
            return arr;
        }

        public int[][] GetJaggedArray()
        {
            int[][] arr = new int[PassengersArray.Length][];
            for (int i = 0; i < PassengersArray.Length; i++)
            {
                arr[i] = new int[] { PassengersArray[i].PassengerId, PassengersArray[i].Survived ? 1 : 0, PassengersArray[i].Pclass, PassengersArray[i].Age };
            }
            return arr;
        }

        public int[,] SurvivalFrequencyByClassAndGenderArray()
        {
            int[,] freq = new int[3, 2]; 
            for (int i = 0; i < PassengersArray.Length; i++)
            {
                if (!PassengersArray[i].Survived) continue;
                int classIndex = PassengersArray[i].Pclass - 1; // 0,1,2
                int genderIndex = PassengersArray[i].Sex.ToLower() == "male" ? 0 : 1;
                freq[classIndex, genderIndex]++;
            }
            return freq;
        }
    }
}
