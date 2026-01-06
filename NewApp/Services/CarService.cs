using NewApp.Data;
using NewApp.Models;
using NewApp.Services.Interfaces;

namespace NewApp.Services
{
    internal class CarService : ICarService
    {
        private readonly AppDbContext _context;

        public CarService()
        {
            _context = new AppDbContext();
        }

        public List<Car> GetAll()
        {
            return _context.GetAllCar();
        }

        public Car? GetById(int id)
        {
            return _context.GetAllCar().SingleOrDefault(n => n.Id == id);
        }

        public List<Car> SearchByModel(string model)
        {
            var cars = _context.GetAllCar();

            if (string.IsNullOrWhiteSpace(model))
            {
                return cars;
            }

            return cars
                .Where(n => n.Model.Contains(model.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Car> FilterByBrand(string brand)
        {
            var cars = _context.GetAllCar();

            if (string.IsNullOrWhiteSpace(brand))
            {
                return cars;
            }

            return cars
                .Where(n => n.Brand.Equals(brand.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }


        public List<Car> SortByYear(bool asc)
        {
            var cars = _context.GetAllCar();

            return asc ? cars.OrderBy(n => n.Year).ThenBy(n => n.Model).ToList()
                : cars.OrderByDescending(n => n.Year).ThenByDescending(n => n.Model).ToList();

        }


    }
}
