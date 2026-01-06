using NewApp.Models;


namespace NewApp.Data
{
    internal class AppDbContext
    {
        public List<Car> GetAllCar()
        {
            var cars = new List<Car>
            {
            new Car {Id = 1, Model = "Model S", Brand = "Tesla", Year = 2022, Description = "Fully electric" },
            new Car {Id = 2, Model = "Mustang GT", Brand = "Ford", Year = 2021, Description = "Classic American" },
            new Car {Id = 3, Model = "Civic Type R", Brand = "Honda", Year = 2020, Description = "Sporty hatchback" },
            new Car {Id = 4, Model = "911 Carrera", Brand = "Porsche", Year = 2019, Description = "Luxury sports" },
            new Car {Id = 5, Model = "Camry Hybrid", Brand = "Toyota", Year = 2022, Description = "Efficient sedan" },
            new Car {Id = 6, Model = "Model 3", Brand = "Tesla", Year = 2023, Description = "Compact electric" },
            new Car {Id = 7, Model = "F-150 Raptor", Brand = "Ford", Year = 2020, Description = "Off-road pickup" },
            new Car {Id = 8, Model = "A6 Avant", Brand = "Audi", Year = 2024, Description = "Premium station" }
        };
            return cars;
        }

    }
}
