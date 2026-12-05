public abstract class Goal
{
  private string _shortName;
  private string _description;
  private string _points;
  
  public Goal(string shortName, string description, string points)
  {
    _shortName = shortName;
    _description = description;
    _points = points;
  }

  public string GetShortName() => _shortName;
  public string GetDescription() => _description;
  public int GetPoints() => int.Parse(_points);

  public abstract int RecordEvent();
  public abstract bool IsComplete();
  public abstract string GetStringRepresentation();

  public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }
}