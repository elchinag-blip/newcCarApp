

using NewApp.Controllers;
using NewApp.Services;
using NewApp.Services.Interfaces;

ICarService service = new CarService();
CarController car = new CarController(service);

//car.ShowAllCar();

//car.ShowById();

//car.FilterByBrand();

//car.SearchByModel();

//car.SortByYear();