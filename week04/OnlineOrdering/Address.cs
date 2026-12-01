public class Address
{
    private string _street;
    private string _city;
    private string _state;
    private int _zipcode;
    private string _country;
    public Address(string street, string city, string state, int zipcode, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _zipcode = zipcode;
        _country = country;
    }
    public bool GetUsa()
    {
        if (string.Equals(_country, "usa", StringComparison.OrdinalIgnoreCase))
        {
            return true;            
        }
        return false;
    }


    public string GetAddress()
    {
        string display = $"{_street}\n{_city} {_state} {_zipcode} {_country}";
        return display;
    }


}