namespace DS9.Domain;
public sealed class Course(int capacity) {
  public int Capacity {get;} = capacity > 0 ? capacity : throw new ArgumentOutOfRangeException(nameof(capacity));
  private readonly HashSet<string> students = new(StringComparer.OrdinalIgnoreCase);
  public int Enrolled => students.Count;
  public void Enrol(string student) {
    ArgumentException.ThrowIfNullOrWhiteSpace(student); student = student.Trim();
    if (students.Contains(student) || Enrolled >= Capacity) throw new InvalidOperationException("Duplicate or full");
    students.Add(student);
  }
  public bool Withdraw(string student) => students.Remove(student.Trim());
}
