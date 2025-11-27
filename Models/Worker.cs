namespace Models;

using Models.Abstractions;

public class Worker : Employee
{
    private int _hourlyRate = 1;
    private ushort _hoursWorked = 8*5;
    public int HourlyRate
    {
        get => _hourlyRate;
        set => _hourlyRate = value > 0 ? value : 1; 
    }
    public ushort HoursWorked
    {
        get => _hoursWorked;
        set => _hoursWorked = (value >= 0 && value < 24*7) ? value : (ushort)(8*5);
    }
    public Worker() { }
    public Worker(string lastName, ushort birthYear, int hourlyRate, ushort hoursWorked) : base(lastName, birthYear)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }
    public override string ToString()
    {
        return "Worker\n" + base.ToString() + $"\nHourly Rate: {HourlyRate}\nHours Worked: {HoursWorked}";
    }
}