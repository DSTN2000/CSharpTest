namespace Models.Abstractions;

using System.Xml.Serialization;
using Models;

[XmlInclude(typeof(Manager))]
[XmlInclude(typeof(Worker))]
public abstract class Employee
{
    private string _lastName = "Unknown";
    private ushort _birthYear = 2000;

    public string LastName {
        get => _lastName;
        set => _lastName = string.IsNullOrEmpty(value) ? "Unknown" : value;
    }

    public ushort BirthYear {
        get => _birthYear;
        set => _birthYear = (value > 0 && value < 2023-18) ? value : (ushort)2000;
    }

    // helper property
    public ushort Age => (ushort)(2023 - _birthYear);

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