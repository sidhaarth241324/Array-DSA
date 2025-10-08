using TitanicMVC.Models;
using TitanicMVC.Controllers;
using TitanicMVC.Views;

namespace TitanicMVC
{
	class Program
	{
		static void Main(string[] args)
		{
			PassengerModel model = new PassengerModel();
			PassengerController controller = new PassengerController(model);
			ConsoleView view = new ConsoleView(controller);
			view.ShowMenu();
		}
	}
}
