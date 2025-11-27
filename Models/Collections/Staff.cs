namespace Models.Collections;

using System.Text;
using Models.Abstractions;

public class Staff : List<Employee>
{
    public ushort AvgAge => (ushort)(2023 - this.Average(x => x.BirthYear));
    public override string ToString()
    {
        StringBuilder representation = new();
        representation.AppendLine("List of Employees:");
        foreach (Employee employee in this)
        {
            representation.AppendLine(employee.ToString() + '\n');
        }
        return representation.ToString();
    }
}