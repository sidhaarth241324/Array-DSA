using TitanicMVC.Models;

namespace TitanicMVC.Controllers
{
    public class PassengerController
    {
        private PassengerModel model;

        public PassengerController(PassengerModel model)
        {
            this.model = model;
        }

        public void LoadData(string path) => model.LoadFromCsv(path);
        public Passenger SearchByName(string name) => model.LinearSearchByName(name);
        public Passenger SearchById(int id) => model.BinarySearchById(id);
        public void SortByAge() => model.BubbleSortByAge();
        public void SortByFare() => model.BubbleSortByFare();
        public void SortBySurvival() => model.BubbleSortBySurvival();
        public int[,] GetRectangularArray() => model.GetRectangularArray();
        public int[][] GetJaggedArray() => model.GetJaggedArray();
        public int[,] GetSurvivalFrequencyArray() => model.SurvivalFrequencyByClassAndGenderArray();

        public int PassengersLength() => model.PassengersArray.Length;
        public Passenger GetPassengerByIndex(int i) => model.PassengersArray[i];
    }
}
