public class Swimming : Activity
{
    private float _laps;
    private double _distance;
    private double _speed;
    private double _pace;
    
    public Swimming(string activity, string date, int minutes, int laps) : base(activity, date, minutes)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
       return _distance = _laps * 50 / 1000 * 0.62;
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