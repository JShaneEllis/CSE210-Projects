public class Running : Activity
{
    private double _distance;
    private double _speed;
    private double _pace;
    public Running(string activity, string date, float minutes, int distance) : base(activity, date, minutes) 
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        _speed = (_distance / _minutes) * 60;
        return _speed;
    }
    public override double GetPace()
    {
        _pace = _minutes / _distance;
        return _pace;
    }    
    
    
}