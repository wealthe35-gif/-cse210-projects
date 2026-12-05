using System;
public class SimpleGoal : Goal
{
  private bool _isComplete;

  public SimpleGoal(string name, string description, string points) 
    : base(name, description, points)
  {
    _isComplete = false;
  }

  public SimpleGoal(string name, string description, string points, bool isComplete) 
    : base(name, description, points)
  {
    _isComplete = isComplete;
  }

  public override int RecordEvent()
  {
    if (!_isComplete)
    {
      _isComplete = true;
      return GetPoints();
    }
      Console.WriteLine("This goal is already completed!");
      return 0;
  }

  public override bool IsComplete()
  {
    return _isComplete;
  }

  public override string GetStringRepresentation()
  {
    return $"SimpleGoal:{GetShortName()},{GetDescription()},{GetPoints()},{_isComplete}";
  }
}
