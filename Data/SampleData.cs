using System;
using System.Linq;
using _6lab.Data; 
using _6lab.Models;

public static class SampleData
{
    public static void Initialize(ShoppingContext context)
    {
        if (context.Customers.Any() || context.Products.Any())
        {
            return;
        }

        var customers = new Customer[]
        {
            new Customer { FirstName = "Ivan", LastName = "Ivanov", Address = "Kyiv", Discount = 0 },
            new Customer { FirstName = "Petro", LastName = "Petrov", Address = "Lviv", Discount = 5 },
            new Customer { FirstName = "Olga", LastName = "Sydorenko", Address = "Odesa", Discount = 10 }
        };
        context.Customers.AddRange(customers);
        context.SaveChanges();

        var supermarkets = new Supermarket[]
        {
            new Supermarket { Name = "Silpo", Address = "Kyiv, Khreschatyk 1" },
            new Supermarket { Name = "ATB", Address = "Lviv, Rynok Sq 2" },
            new Supermarket { Name = "Auchan", Address = "Odesa, Port 3" },
            new Supermarket { Name = "Metro", Address = "Kyiv, Ring Road" } // Для перевірки пагінації
        };
        context.Supermarkets.AddRange(supermarkets);
        context.SaveChanges();

        var products = new Product[]
        {
            new Product { Name = "Milk", Price = 25 },
            new Product { Name = "Bread", Price = 15 },
            new Product { Name = "Eggs", Price = 40 },
            new Product { Name = "Cola", Price = 20 },
            new Product { Name = "Chocolate", Price = 35 }
        };
        context.Products.AddRange(products);
        context.SaveChanges();

    }
}