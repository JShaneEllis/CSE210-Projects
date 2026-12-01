public class Customer
{   private string _name;
    private Address _address;
    
    
    public Customer(string name, Address address)
        {
            _name = name;
            _address = address;
        }
    public bool Usa()
    {
        return true;
    }
    public string GetLabel()
    {
        string address = GetAddress();
        
        return $"{_name}\n{address}";
    }
    public string GetAddress()
        {
           string address = _address.GetAddress();
           return address;
        }

}