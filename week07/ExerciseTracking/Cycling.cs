public class Cycling : Activity
{
    private double _distance;
    private double _speed;
    private double _pace;
    
    public Cycling(string activity, string date, float minutes, int speed) : base(activity, date, minutes)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
       return _distance = _speed * (_minutes / 60);
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        _pace = 60 / _speed;
        return _pace;
    }
}