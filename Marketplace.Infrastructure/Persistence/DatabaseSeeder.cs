using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Infrastructure.Persistence
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, int totalCustomers = 500, int totalContractors = 50)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var existingCustomers = await context.Customers.CountAsync();
            if (existingCustomers >= totalCustomers)
                return; // DB already has enough customers -> do nothing

            var toAdd = totalCustomers - existingCustomers;
            var customers = GenerateCustomers(toAdd).ToList();
            await context.Customers.AddRangeAsync(customers);
            await context.SaveChangesAsync();

            var existingContractors = await context.Contractors.CountAsync();
            if (existingContractors < totalContractors)
            {
                var contractors = GenerateContractors(totalContractors - existingContractors).ToList();
                await context.Contractors.AddRangeAsync(contractors);
                await context.SaveChangesAsync();
            }
        }

        private static IEnumerable<Customer> GenerateCustomers(int count)
        {
            var firstNames = new[] { "Alex", "Sam", "Chris", "Taylor", "Pat", "Jordan", "Casey", "Morgan", "Avery", "Jamie" };
            var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Wilson", "Anderson" };
            var rnd = new Random();

            for (int i = 0; i < count; i++)
            {
                yield return new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = firstNames[rnd.Next(firstNames.Length)],
                    LastName = lastNames[rnd.Next(lastNames.Length)] + rnd.Next(1, 1000)
                };
            }
        }

        private static IEnumerable<Contractor> GenerateContractors(int count)
        {
            var names = new[] { "ABC Construction", "XYZ Builders", "Prime Contractors", "Metro Works", "Pinnacle Group" };
            var rnd = new Random();

            for (int i = 0; i < count; i++)
            {
                yield return new Contractor
                {
                    Id = Guid.NewGuid(),
                    Name = names[rnd.Next(names.Length)] + " " + rnd.Next(1, 1000),
                    Rating = Math.Round((decimal)(3.0 + rnd.NextDouble() * 2.0), 1)
                };
            }
        }
    }
}