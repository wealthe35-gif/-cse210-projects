using System;
public class ChecklistGoal : Goal
{
  private int _amountCompleted;
  private int _target;
  private int _bonus;

  public ChecklistGoal(string name, string description, string points, int target, int bonus) 
    : base(name, description, points)
  {
    _amountCompleted = 0;
    _target = target;
    _bonus = bonus;
  }

  public ChecklistGoal(string name, string description, string points, int bonus, int target, int amountCompleted) 
    : base(name, description, points)
  {
    _bonus = bonus;
    _target = target;
    _amountCompleted = amountCompleted;
  }

  public override int RecordEvent()
  {
    if (IsComplete())
    {
      Console.WriteLine("You have already completed all target steps for this goal!");
      return 0;
    }

    _amountCompleted++;
    int earnedPoints = GetPoints();

    if (_amountCompleted == _target)
    {
      earnedPoints += _bonus;
      Console.WriteLine($"*** BONUS UNLOCKED! You earned an extra {_bonus} points! ***");
    }

    return earnedPoints;
  }

  public override bool IsComplete()
  {
    return _amountCompleted >= _target;
  }

  public override string GetDetailsString()
  {
    string checkbox = IsComplete() ? "[X]" : "[ ]";
    return $"{checkbox} {GetShortName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
  }

  public override string GetStringRepresentation()
  {
    return $"ChecklistGoal:{GetShortName()},{GetDescription()},{GetPoints()},{_bonus},{_target},{_amountCompleted}";
  }
}
