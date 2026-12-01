public class Product
{
    private string _productName;

    private string _productId;

    private float _price;

    private float _quanity;

    public float GetTotal()
    {
        float total =  _price * _quanity;
        return total;
    }

    public Product(string productName, string productId, float price, float quanity)
    {
        _productName = productName;
        _productId = productId;
        _price = price;
        _quanity = quanity;

    }
    public string GetDisplay()
    {
        
        
        string display = $"{_productName} # {_productId} qty: {_quanity} {_price:C}";          
        
        return display;

    }



}