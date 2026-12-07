using AutoRentManager.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using static AutoRentManager.Data.Enums.CarCategoryType;
using static AutoRentManager.Data.Enums.FuelType;
using static AutoRentManager.Data.Enums.TransmissionType;

namespace AutoRentManager.Data.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>().HasData(
                new Car
                {
                    Id = 2,
                    Brand = "BMW",
                    Model = "760L",
                    Year = 2024,
                    Category = CarCategoryTypes.Luxury,
                    Description = "fast",
                    ImageUrl = "/images/cars/bmw760l.jpg",
                    RegistrationNumber = "CB0001AA",
                    PricePerDay = 299.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 3,
                    Brand = "bmw",
                    Model = "340i",
                    Year = 2025,
                    Category = CarCategoryTypes.Sport,
                    Description = "fast",
                    ImageUrl = "/images/cars/bmw340i.jpg",
                    RegistrationNumber = "CB0002AA",
                    PricePerDay = 190.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 4,
                    Brand = "Bmw",
                    Model = "X5m",
                    Year = 2025,
                    Category = CarCategoryTypes.SUV,
                    Description = "Suv",
                    ImageUrl = "/images/cars/bmwX5m.jpg",
                    RegistrationNumber = "CB0030AA",
                    PricePerDay = 340.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 5,
                    Brand = "Van",
                    Model = "Exotic",
                    Year = 2025,
                    Category = CarCategoryTypes.Van,
                    Description = "Van you can drive around with all of your friends",
                    ImageUrl = "/images/cars/van.jpg",
                    RegistrationNumber = "CB0040AA",
                    PricePerDay = 189.00m,
                    FuelType = FuelTypes.Hybrid,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 6,
                    Brand = "BMW",
                    Model = "M5comp",
                    Year = 2022,
                    Category = CarCategoryTypes.Sport,
                    Description = "Best 5-series",
                    ImageUrl = "/images/cars/bmwM5Comp.jpg",
                    RegistrationNumber = "CB1133AA",
                    PricePerDay = 450.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 8,
                    Brand = "BMW",
                    Model = "M4",
                    Year = 2025,
                    Category = CarCategoryTypes.Sport,
                    Description = "Track beast",
                    ImageUrl = "/images/cars/bmwM4.jpg",
                    RegistrationNumber = "CB0450AA",
                    PricePerDay = 359.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 16,
                    Brand = "Mercedes-Benz",
                    Model = "E350",
                    Year = 2021,
                    Category = CarCategoryTypes.Luxury,
                    Description = "Comfortable luxury sedan with excellent performance.",
                    ImageUrl = "/images/cars/merce350.jpg",
                    RegistrationNumber = "CB3500AA",
                    PricePerDay = 145.00m,
                    FuelType = FuelTypes.Diesel,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 17,
                    Brand = "Audi",
                    Model = "A6",
                    Year = 2022,
                    Category = CarCategoryTypes.Luxury,
                    Description = "Elegant business sedan with premium comfort.",
                    ImageUrl = "/images/cars/AudiA6.jpg",
                    RegistrationNumber = "CB6000AA",
                    PricePerDay = 155.00m,
                    FuelType = FuelTypes.Diesel,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 18,
                    Brand = "Toyota",
                    Model = "Corolla",
                    Year = 2021,
                    Category = CarCategoryTypes.Economy,
                    Description = "Reliable and economical car for everyday driving.",
                    ImageUrl = "/images/cars/Toyota.jpg",
                    RegistrationNumber = "CB2100AA",
                    PricePerDay = 85.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 19,
                    Brand = "Volkswagen",
                    Model = "Passat",
                    Year = 2022,
                    Category = CarCategoryTypes.Luxury,
                    Description = "Spacious sedan suitable for long journeys.",
                    ImageUrl = "/images/cars/Passat.jpg",
                    RegistrationNumber = "CB2200AA",
                    PricePerDay = 120.00m,
                    FuelType = FuelTypes.Diesel,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 20,
                    Brand = "Audi",
                    Model = "Q5",
                    Year = 2022,
                    Category = CarCategoryTypes.SUV,
                    Description = "Premium SUV offering comfort and practicality.",
                    ImageUrl = "/images/cars/Q6.jpg",
                    RegistrationNumber = "CB5200AA",
                    PricePerDay = 165.00m,
                    FuelType = FuelTypes.Diesel,
                    TransmissionType = TransmissionTypes.Automatic
                },
                new Car
                {
                    Id = 21,
                    Brand = "Skoda",
                    Model = "Octavia",
                    Year = 2021,
                    Category = CarCategoryTypes.Economy,
                    Description = "Practical and economical family car.",
                    ImageUrl = "/images/cars/Skoda.jpg",
                    RegistrationNumber = "CB1300AA",
                    PricePerDay = 95.00m,
                    FuelType = FuelTypes.Diesel,
                    TransmissionType = TransmissionTypes.Manual
                },
                new Car
                {
                    Id = 22,
                    Brand = "Porsche",
                    Model = "Macan",
                    Year = 2022,
                    Category = CarCategoryTypes.SUV,
                    Description = "Premium SUV combining sporty performance and everyday comfort.",
                    ImageUrl = "/images/cars/porsce.jpg",
                    RegistrationNumber = "CB2200BB",
                    PricePerDay = 220.00m,
                    FuelType = FuelTypes.Petrol,
                    TransmissionType = TransmissionTypes.Automatic
                });
        }
    }
}
