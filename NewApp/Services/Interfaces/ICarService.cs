using NewApp.Models;

namespace NewApp.Services.Interfaces
{
    internal interface ICarService
    {
        List<Car> GetAll();

        Car GetById(int id);

        List<Car> SearchByModel(string model);

        List<Car> FilterByBrand(string brand);

        List<Car> SortByYear(bool asc);

    }
}
