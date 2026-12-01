using System;

class Program
{
    static void Main(string[] args)
    {
        Order o1 = new Order();
        Address a1 = new Address("390 Main St", "East Aurora", "NY", 14041, "USA");
        Customer c1 = new Customer("Justin Kay", a1);
        o1.AddCustomer(c1);
        Product p1 = new Product("Headphones", "HP11012", 10.00f, 3);
        o1.AddProduct(p1);     
        Product p2 = new Product("Mouse", "MO10013", 12.00f, 1);
        o1.AddProduct(p2);
        (string label, float total) = o1.PackingLabel();
        if (a1.GetUsa())
        {
            total += 5;
        }
        else
        {
            total += 35;  
        }
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine($"{label}");
        Console.WriteLine($"Total: {total:C}");
        string shippingLabel = o1.ShippingLabel();
        Console.WriteLine($"{shippingLabel}");
        
        
        
        
        
        
        
        
        
        
        
        
       
    }
}