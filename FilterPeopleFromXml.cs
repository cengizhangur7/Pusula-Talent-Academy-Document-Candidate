using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;

public static class FilterPeopleFromXmlSolver
{
    // This method parses the given XML string and filters people based on given criteria.
    // It returns a JSON object containing names, total salary, average salary, max salary, and count
    public static string FilterPeopleFromXml(string xmlData)
    {
        if(string.IsNullOrWhiteSpace(xmlData))
            return JsonSerializer.Serialize(new {
                Names = new List<string>(),
                TotalSalary = 0,
                AverageSalary = 0,
                MaxSalary = 0,
                Count = 0
            });

        XDocument doc = XDocument.Parse(xmlData);
        var people = doc.Descendants("Person")
                        .Select(p => {
                            string name = (string?)p.Element("Name") ?? string.Empty;
                            int age = (int?)p.Element("Age") ?? 0;
                            string department = (string?)p.Element("Department") ?? string.Empty;
                            int salary = (int?)p.Element("Salary") ?? 0;
                            string hireDateStr = (string?)p.Element("HireDate") ?? string.Empty;
                            DateTime hireDate;
                            if (!DateTime.TryParse(hireDateStr, out hireDate))
                            {
                                hireDate = DateTime.MinValue;
                            }
                            return new {
                                Name = name,
                                Age = age,
                                Department = department,
                                Salary = salary,
                                HireDate = hireDate
                            };
                        })
                        .Where(p => p.Age > 30 && p.Department == "IT" && p.Salary > 5000 && p.HireDate.Year < 2019)
                        .OrderBy(p => p.Name)
                        .ToList();

        var result = new {
            Names = people.Select(p => p.Name).ToList(),
            TotalSalary = people.Sum(p => p.Salary),
            AverageSalary = people.Any() ? (int)people.Average(p => p.Salary) : 0,
            MaxSalary = people.Any() ? people.Max(p => p.Salary) : 0,
            Count = people.Count
        };

        return JsonSerializer.Serialize(result);
    }
}
