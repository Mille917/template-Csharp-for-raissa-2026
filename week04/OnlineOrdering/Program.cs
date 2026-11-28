using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
       Address address1 = new Address("742 Evergreen Terrace", "Springfield","IL", "USA");
       Customer customer1 = new Customer("Claire Bennet", address1);
       List<Product> products1 = new List<Product>
       {
           new Product("Wireless Mouse", "PRD-101", 25.00, 2),
           new Product("Mechanical Keyboard", "PRD-204", 75.00, 1)
       };
       Order order1 = new Order(customer1, products1);
       
       Address address2 = new Address("18 Avenue de la justice", "Kinshasa", "Kinshasa", "DRC");
       Customer customer2 = new Customer("Marc Tshibangu", address2);
       List<Product> products2 = new List<Product>
       {
           new Product("USB-C Hub", "PRD-305", 30.00, 2),
           new Product("Webcam 1080p", "PRD-519", 15.00, 2)
       };
       Order order2 = new Order(customer2, products2);

       List<Order> orders = new List<Order> {order1, order2};
       foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.CalculateTotalCost():F2}");
            Console.WriteLine("------------------------------------------");
        }

    }
}