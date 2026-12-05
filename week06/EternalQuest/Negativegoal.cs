using System;
public class NegativeGoal : Goal
{
  public NegativeGoal(string name, string description, string points) 
    : base(name, description, points)
  {
  }

  public override int RecordEvent()
  {
    return -Math.Abs(GetPoints());
  }

  public override bool IsComplete()
  {
    return false;
  }

  public override string GetDetailsString()
  {
    return $"[!] {GetShortName()} ({GetDescription()}) -- Habit Penalty: -{Math.Abs(GetPoints())} pts";
  }

  public override string GetStringRepresentation()
  {
    return $"NegativeGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
  }
}
