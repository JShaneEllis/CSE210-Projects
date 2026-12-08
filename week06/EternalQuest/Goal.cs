public abstract class Goal
{
    protected string _typeGoal;
    protected string _shortName;
    protected string _description;
    protected int _points;
    protected bool _iscomplete;
    public Goal(string typeGoal, string name, string descreption, int points, bool isComplete= false)
    {
        _typeGoal = typeGoal;
        _shortName = name;
        _description = descreption;
        _points = points;
        _iscomplete = isComplete;
    }
    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
       string checkBox = "";
       bool done = IsComplete();
       if (done)
        {
            checkBox = "[x]";
        }
        else
        {
            checkBox = "[ ]";
        }

       string detail = $"{checkBox} {_shortName} ({_description})";
       return detail;
    }
    public abstract string GetStringRepresentation();
    public string GetName()
    {
        return _shortName;
    }
    public virtual int GetPoints()
    {
       
        return _points;
    }
    

}