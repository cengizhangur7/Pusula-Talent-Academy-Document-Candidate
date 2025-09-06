using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public static class FilterEmployeesSolver
{
    // This method filters employees based on given conditions and returns statistics as JSON
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        if (employees == null)
        {
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0m,
                AverageSalary = 0m,
                MinSalary = 0m,
                MaxSalary = 0m,
                Count = 0
            });
        }

        var filtered = employees
            .Where(e => e.Age >= 25 && e.Age <= 40)
            .Where(e => e.Department == "IT" || e.Department == "Finance")
            .Where(e => e.Salary >= 5000m && e.Salary <= 9000m)
            .Where(e => e.HireDate >= new DateTime(2017, 12, 31))
            .ToList();

        var names = filtered
            .Select(e => e.Name)
            .OrderByDescending(n => n.Length)
            .ThenBy(n => n)
            .ToList();

        var result = new
        {
            Names = names,
            TotalSalary = filtered.Sum(e => e.Salary),
            AverageSalary = filtered.Any() ? Math.Round(filtered.Average(e => e.Salary), 2) : 0m,
            MinSalary = filtered.Any() ? filtered.Min(e => e.Salary) : 0m,
            MaxSalary = filtered.Any() ? filtered.Max(e => e.Salary) : 0m,
            Count = filtered.Count
        };

        return JsonSerializer.Serialize(result);
    }
}
