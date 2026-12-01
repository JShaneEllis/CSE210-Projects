public class Order()
{
    
    public List<Product> _products = new List<Product>();
    public List<Customer> _customer = new List<Customer>();
    public void AddProduct(Product product)
    {
        _products.Add(product);        
    }
    public void AddCustomer(Customer customer)
    {
        _customer.Add(customer);
    }
    public float Total()
    {
        return 0;   
    }
    public bool Usa()
    {        
        return true;
    }
    public (string, float) PackingLabel()
    {
        string text = "";        
        string display = "";
            float productTotal = 0;
            for ( int i = 0; i < _products.Count; i ++)
            {
                text += "\n" + _products[i].GetDisplay();    
                display = $"{text}";
            }         
             
            for ( int i = 0; i < _products.Count; i ++)
            {                
                productTotal += _products[i].GetTotal();
            }         
            bool usa = (_customer[0].Usa());
            if (usa)
            {
                productTotal += 5;
            }
            else
            {
                productTotal += 35;  
            }
            return (display, productTotal);
    }
    public string ShippingLabel()
    {
        string label = _customer[0].GetLabel(); 
        return label;
    }
     


}