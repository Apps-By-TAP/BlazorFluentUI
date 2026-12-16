using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

#nullable enable

namespace AppsByTAP.BlazorFluentUI.Demo.Pages.Components
{
    public enum Department
    {
        Engineering,
        Sales,
        Marketing,
        Support,
        [Display(Name = "Human resources")]
        HumanResources,
    }

    public class Employee
    {
        public int Id { get; set; }

        [Display(Name = "First name")]
        public string FirstName { get; set; } = "";

        [Display(Name = "Last name")]
        public string LastName { get; set; } = "";

        public Department Department { get; set; }

        public string City { get; set; } = "";

        [Display(Name = "Hire date")]
        public DateTime HireDate { get; set; }

        public decimal Salary { get; set; }

        [Display(Name = "Remote")]
        public bool IsRemote { get; set; }

        public string Notes { get; set; } = "";
    }

    public class OrgUnit
    {
        public string Name { get; set; } = "";
        public string Manager { get; set; } = "";
        public int Headcount { get; set; }
        public List<OrgUnit> Children { get; set; } = new();
    }

    public static class GridDemoData
    {
        private static readonly string[] FirstNames = { "Ava", "Liam", "Noah", "Emma", "Olivia", "Mason", "Sophia", "Lucas", "Mia", "Ethan", "Amelia", "Logan", "Harper", "James", "Ella", "Aria" };
        private static readonly string[] LastNames = { "Smith", "Johnson", "Brown", "Garcia", "Miller", "Davis", "Martinez", "Lopez", "Wilson", "Anderson", "Thomas", "Moore", "Clark", "Lewis" };
        private static readonly string[] Cities = { "Seattle", "Austin", "Denver", "Boston", "Chicago", "Atlanta", "Portland", "Phoenix" };

        /// <summary>Deterministic sample employees.</summary>
        public static List<Employee> Employees(int count)
        {
            var random = new Random(42);
            return Enumerable.Range(1, count).Select(i => new Employee
            {
                Id = i,
                FirstName = FirstNames[random.Next(FirstNames.Length)],
                LastName = LastNames[random.Next(LastNames.Length)],
                Department = (Department)random.Next(5),
                City = Cities[random.Next(Cities.Length)],
                HireDate = new DateTime(2012, 1, 1).AddDays(random.Next(5000)),
                Salary = 45000 + (random.Next(120) * 1000),
                IsRemote = random.Next(3) == 0,
                Notes = i % 4 == 0 ? "Leads the quarterly planning review and mentors two new hires on the team." : "",
            }).ToList();
        }

        public static List<OrgUnit> Organization() => new()
        {
            new OrgUnit
            {
                Name = "Engineering", Manager = "Ava Smith", Headcount = 42,
                Children =
                {
                    new OrgUnit { Name = "Platform", Manager = "Liam Brown", Headcount = 18,
                        Children = { new OrgUnit { Name = "Storage", Manager = "Mia Lopez", Headcount = 7 }, new OrgUnit { Name = "Networking", Manager = "Ethan Clark", Headcount = 11 } } },
                    new OrgUnit { Name = "Apps", Manager = "Emma Davis", Headcount = 24 },
                },
            },
            new OrgUnit
            {
                Name = "Sales", Manager = "Noah Garcia", Headcount = 30,
                Children = { new OrgUnit { Name = "North America", Manager = "Olivia Moore", Headcount = 16 }, new OrgUnit { Name = "Europe", Manager = "Lucas Wilson", Headcount = 14 } },
            },
            new OrgUnit { Name = "Support", Manager = "Sophia Thomas", Headcount = 12 },
        };
    }
}
