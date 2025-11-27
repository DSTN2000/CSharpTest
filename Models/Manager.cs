namespace Models;

using Models.Abstractions;

public class Manager : Employee
{
    private int _salary = 100_000;
    public int Salary {
        get => _salary;
        set => _salary = value > 0 ? value : 100_000;
    }
    public Manager() { }
    public Manager(string lastName, ushort birthYear, int salary) : base(lastName, birthYear)
    {
        Salary = salary;
    }
    public override string ToString()
    {
        return "Manager\n" + base.ToString() + $"\nSalary: ${Salary}";
    }
}