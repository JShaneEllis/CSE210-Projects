public abstract class Goal
{
    protected string _typeGoal;
    protected string _shortName;
    protected string _description;
    protected string _points;
    protected bool _iscomplete;
    public Goal(string typeGoal, string name, string descreption, string points, bool isComplete)
    {
        _typeGoal = typeGoal;
        _shortName = name;
        _description = descreption;
        _points = points;
    }
    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
        return "";
    }
    public abstract string GetStringRepresentation();

    
    

}