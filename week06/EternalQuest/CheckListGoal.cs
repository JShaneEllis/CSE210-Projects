public class CheckListGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    public CheckListGoal(string typeGoal,string name, string descreption, int points, int bonus, int target, int amountCompleted, bool isComplete = false) : base(typeGoal, name, descreption, points, isComplete)
    {
        _typeGoal = typeGoal;
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }
    public override void RecordEvent()
    {
        if (_target != _amountCompleted)
        {
            _amountCompleted += + 1;
            IsComplete();    
        }
        
    }
    public override bool IsComplete()
    {
        if (_target == _amountCompleted)
        {
            return true;
        }
        return false;
    }
    public override string GetDetailsString()
    {
        string checkBox = "";
        if (IsComplete())
        {
            checkBox = "[x]";
        }
        else
        {
            checkBox = "[ ]";
        }

        string detail = $"{checkBox} {_shortName} ({_description}) --- Currently completed: {_amountCompleted}/{_target}";
        return detail;
    }
    public override string GetStringRepresentation()
    {
        string list = $"{_typeGoal},{_shortName},{_description},{_points},{_bonus},{_target},{_amountCompleted}";
        return list;
    }
    public override int GetPoints()
    {
        return IsComplete() ? _points + _bonus : _points;
    }
}