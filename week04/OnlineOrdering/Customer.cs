public class Customer
{    private string _name;
    private string _address;
    public List<Address> address = new List<Address>();
    
    public Customer(string name, Address address)
        {
            _name = name;
        }
    public bool Usa()
    {
        return true;
    }
    
    public string GetAddress()
        {
            return "";
        }

}