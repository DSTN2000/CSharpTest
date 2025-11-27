namespace Services;

using System;
using System.IO;
using System.Xml.Serialization;
using Models;
using Models.Abstractions;
using Models.Collections;

public class XMLGenerationService
{
    private static readonly Random _rng = new();
    private const string AssetsDir = "Assets";

    public string GenerateNewStaffSet(string filename = "StaffSet.xml")
    {
        var StaffSet = CreateRandomStaffSet();
        string filePath = Path.Combine(AssetsDir, filename);
        SaveStaffSetToXml(StaffSet, filePath);
        return Path.GetFullPath(filePath);
    }

    private Staff CreateRandomStaffSet()
    {
        var staffSet = new Staff();
        int EmployeeCount = _rng.Next(2, 5);

        for (int i = 0; i < EmployeeCount; i++)
        {
            staffSet.Add(CreateRandomEmployee());
        }
        return staffSet;
    }

    private Employee CreateRandomEmployee()
    {
        var lastNames = new[] { "Doe", "Smith", "Snow", "Simpson", "James" };

        if (_rng.NextDouble() > 0.5) // 50% chance
        {
            return new Manager(
                lastNames[_rng.Next(lastNames.Length)],
                (ushort)_rng.Next(2023-100, 2023-18),
                (int)_rng.Next(30_000, 1_000_000)
            );
        }
        else
        {
            return new Worker(
                lastNames[_rng.Next(lastNames.Length)],
                (ushort)_rng.Next(2023-100, 2023-18),
                (int)_rng.Next(0, 10),
                (ushort)_rng.Next(6*4, 12*7)
            );
        }
    }

    private void SaveStaffSetToXml(Staff staffSet, string filePath)
    {
        var serializer = new XmlSerializer(typeof(Staff));
        
        Directory.CreateDirectory(AssetsDir);

        using (var writer = new StreamWriter(filePath))
        {
            serializer.Serialize(writer, staffSet);
        }
    }
}
