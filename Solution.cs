using System.Xml.Serialization;
using Models;
using Models.Abstractions;
using Models.Collections;
using Services;

var generationService = new XMLGenerationService();
string filePath = generationService.GenerateNewStaffSet("staff.xml");
Console.WriteLine($"Generated a random StaffSet and saved it to: {filePath}");

using var writer = new StreamWriter(Path.Combine("Assets", "output.log"));

var deserializer = new XmlSerializer(typeof(Staff));
Staff staffSet;
using (var reader = new StreamReader(filePath))
{
    staffSet = (Staff)deserializer.Deserialize(reader)!;
}

Console.WriteLine("\nInitial Staff Set");
writer.WriteLine("\nInitial Staff Set");
Console.WriteLine(staffSet);
Console.WriteLine("---\n");
writer.WriteLine("---\n");

#region Subtasks
// 1. Determining whether the company has at least one manager under 30 years old
bool found = staffSet.Exists(x => x.Age < 30);
Console.WriteLine($"Employees under 30 years of age " + (found ? "found" : "not found"));
#endregion