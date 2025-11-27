namespace Models.Abstractions;

public abstract class Employee
{
    private string _lastName = "Unknown";
    private ushort _birthYear = 2000;

    public string LastName {
        get => _lastName;
        set => _lastName = string.IsNullOrEmpty(value) ? "Unknown" : value;
    }

    public string BirthYear {
        get => _birthYear;
        set => (value > 0 && value < 2025) ? value : 2000;
    }

    protected Employee() { }
    protected Employee(string lastName, ushort birthYear)
    {
        LastName = lastName;
        BirthYear = birthYear;
    }

    public override string ToString()
    {
        return $"Last Name: {LastName}\nBirth year: {BirthYear}";
    }
}