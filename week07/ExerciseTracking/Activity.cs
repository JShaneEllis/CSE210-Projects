public abstract class Activity
{
    protected string _activity;
    protected string _date;
    protected float _minutes;
    
    public Activity(string activity, string date, float minutes)
    {
        _activity = activity;
        _date = date;
        _minutes = minutes;
    }    
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public virtual string GetSummary()
    {
        double _distance = GetDistance();
        double _speed = GetSpeed();
        double _pace = GetPace();

        string text = $"{_date} {_activity} ({_minutes}) - Distance: {_distance:f3} miles, Speed: {_speed:f3} mph, Pace: {_pace:f3} min per mile";
        return text;
    }
}