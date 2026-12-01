using System;

class Program
{
    static void Main(string[] args)
    {
        string shippingLabel = "";
        string label = "";
        float total = 0;
        Order o1 = new Order();
        Address a1 = new Address("390 Main St", "East Aurora", "NY", 14041, "USA");
        Customer c1 = new Customer("Justin Kay", a1);
        o1.AddCustomer(c1);
        Product p1 = new Product("Headphones", "HP11012", 10.00f, 3);
        o1.AddProduct(p1);     
        Product p2 = new Product("Mouse", "MO10013", 12.00f, 1);
        o1.AddProduct(p2);
        (label, total) = o1.PackingLabel();
        Console.Clear();
        //Console.WriteLine();
        Console.WriteLine($"{label}");
        Console.WriteLine($"Total: {total:C}\n");
        shippingLabel = o1.ShippingLabel();
        Console.WriteLine($"{shippingLabel}");        
       
        Order o2 = new Order();
        Address a2 = new Address("1234 Main St apt 7a", "Berlin", "", 14041, "Germany");
        Customer c2 = new Customer("Robyn Thines", a2);
        o2.AddCustomer(c2);
        Product p3 = new Product("Silk Roses", "SR15072", 10.45f, 3);
        o2.AddProduct(p3);     
        Product p4 = new Product("Wreath", "WR710213", 34.98f, 1);
        o2.AddProduct(p4);
        Product p5 = new Product("Garland", "GL478747", 27.75f, 2);
        o2.AddProduct(p5);
        (label, total) = o2.PackingLabel();
        Console.WriteLine();
        Console.WriteLine($"{label}");
        Console.WriteLine($"Total: {total:C}\n");
        shippingLabel = o2.ShippingLabel();
        Console.WriteLine($"{shippingLabel}");    



    }
}