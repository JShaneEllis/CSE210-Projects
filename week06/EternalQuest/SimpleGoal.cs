public class SimpleGoal : Goal
{
    bool _isComplete;
    public SimpleGoal(string typeGoal, string name, string descreption, int points, bool isComplete = false) : base(typeGoal, name, descreption, points, isComplete)
    {
        _typeGoal = typeGoal;
        _shortName = name;
        _description = descreption;
        _points = points;
        _isComplete = isComplete;
        GetStringRepresentation();
    }
    public override void RecordEvent()
    {
        
        _isComplete = true;

    }
    public override bool IsComplete()
    {
        if (_isComplete)
        {
            return true;
        }
        return false;
    }
    public override string GetStringRepresentation()
    {
        string list = $"{_typeGoal},{_shortName},{_description},{_points},{_isComplete}";
        return list;
    }

   

}