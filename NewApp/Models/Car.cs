namespace NewApp.Models
{
    internal class Car : BaseEntity
    {
        public int? Year { get; set; }

        public string? Model { get; set; }

        public string? Brand { get; set; }

        public string? Description { get; set; }
    }
}
