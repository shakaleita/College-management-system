using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var c = new Course(2); c.Enrol("S01"); Reject(()=>c.Enrol("s01")); c.Enrol("S02"); Reject(()=>c.Enrol("S03")); Check(c.Enrolled==2); Check(c.Withdraw("S01")); c.Enrol("S03"); Check(c.Enrolled==2); Reject(()=>new Course(0));
Console.WriteLine($"PASS: {passed} domain assertions");
