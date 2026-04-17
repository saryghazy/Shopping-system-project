using System;
using Shopping_system_project.Core;
using Shopping_system_project.Logic;

namespace Shopping_system_project
{
    class Program
    {
        static void Main()
        {
            var cart = new Cart();
            var undoService = new UndoService();
            var service = new CartService(cart, undoService);

            while (true)
            {
                Console.WriteLine("\n==== Shopping System ====");
                Console.WriteLine("1- Add Item");
                Console.WriteLine("2- View Cart");
                Console.WriteLine("3- Remove Item");
                Console.WriteLine("4- Checkout");
                Console.WriteLine("5- Undo");
                Console.WriteLine("6- Redo");
                Console.WriteLine("7- Exit");

                Console.Write("Choose: ");
                int choice;

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Product Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Price: ");
                        decimal price;
                        if (!decimal.TryParse(Console.ReadLine(), out price))
                        {
                            Console.WriteLine("Invalid price.");
                            break;
                        }

                        Console.Write("Quantity: ");
                        int qty;
                        if (!int.TryParse(Console.ReadLine(), out qty))
                        {
                            Console.WriteLine("Invalid quantity.");
                            break;
                        }

                        var product = new Product(name, price);
                        service.Add(product, qty);
                        break;

                    case 2:
                        service.View();
                        break;

                    case 3:
                        Console.Write("Product Name to remove: ");
                        string removeName = Console.ReadLine();
                        service.Remove(removeName);
                        break;

                    case 4:
                        var total = service.Checkout();
                        Console.WriteLine($"Total = {total}");
                        break;

                    case 5:
                        service.Undo();
                        break;

                    case 6:
                        service.Redo();
                        break;

                    case 7:
                        Console.WriteLine("Goodbye 👋");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}