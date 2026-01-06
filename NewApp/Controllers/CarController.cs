using NewApp.Models;
using NewApp.Services.Interfaces;

namespace NewApp.Controllers
{
    internal class CarController
    {
        private readonly ICarService _service;

        public CarController(ICarService service)
        {
            _service = service;
        }

        private void ShowItem(List<Car> datas)
        {
            foreach (var item in datas)
            {
                string data = $"Id: {item.Id}, Model: {item.Model}, Brand: {item.Brand}, Year: {item.Year}, Description{item.Description}";
                Console.WriteLine(data);
            }
        }

        public void ShowAllCar()
        {
            var resCar = _service.GetAll();
            ShowItem(resCar);
        }

        public void ShowById()
        {
            while (true)
            {
                Console.WriteLine("enter id");
                string? idInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(idInput))
                {
                    Console.WriteLine("can't be empty");
                    continue;
                }

                if (!int.TryParse(idInput, out int id))
                {
                    Console.WriteLine("id must be number");
                    continue;
                }

                var resId = _service.GetById(id);

                if (resId == null)
                {
                    Console.WriteLine("data not found");
                    continue;
                }

                ShowItem(new List<Car> { resId });
                return;
            }
        }

        public void SearchByModel()
        {
            while (true)
            {
                Console.WriteLine("enter car model");
                string? model = Console.ReadLine();

                var carModel = _service.SearchByModel(model);

                if (carModel.Count == 0)
                {
                    Console.WriteLine("data not found");
                    continue;
                }

                ShowItem(carModel);
                return;
            }
        }

        public void FilterByBrand()
        {
            while (true)
            {
                Console.WriteLine("enter car brand");
                string brand = Console.ReadLine();

                var carBrand = _service.FilterByBrand(brand);

                if (carBrand.Count == 0)
                {
                    Console.WriteLine("data not found");
                    continue;
                }

                ShowItem(carBrand);
                return;
            }
        }

        public void SortByYear()
        {
            while (true)
            {
                Console.WriteLine("Select 1(asc) or 2(desc)");
                string sortInp = Console.ReadLine();

                bool asc = sortInp == "1";

                if (sortInp != "1" && sortInp != "2")
                {
                    Console.WriteLine("invalid option");
                    continue;
                }

                var resSort = _service.SortByYear(asc);

                foreach (var item in resSort)
                {
                    Console.WriteLine($"Car Model: {item.Model} - Year: {item.Year}");
                }
                return;
            }
        }


    }
}
