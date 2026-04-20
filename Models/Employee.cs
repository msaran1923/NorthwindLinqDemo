using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NorthwindLinqDemo.Models;

[Table("Employees")]
public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required, StringLength(20)]
    public string LastName { get; set; } = default!;

    [Required, StringLength(10)]
    public string FirstName { get; set; } = default!;

    [StringLength(30)] public string? Title           { get; set; }
    [StringLength(25)] public string? TitleOfCourtesy { get; set; }

    public DateTime? BirthDate { get; set; }
    public DateTime? HireDate  { get; set; }

    [StringLength(60)] public string? Address    { get; set; }
    [StringLength(15)] public string? City       { get; set; }
    [StringLength(15)] public string? Region     { get; set; }
    [StringLength(10)] public string? PostalCode { get; set; }
    [StringLength(15)] public string? Country    { get; set; }
    [StringLength(24)] public string? HomePhone  { get; set; }
    [StringLength(4)]  public string? Extension  { get; set; }

    public string?  Notes     { get; set; }
    public int?     ReportsTo { get; set; }
    public string?  PhotoPath { get; set; }

    // Self-referencing hierarchy (Manager -> Reports)
    public Employee? Manager { get; set; }
    public ICollection<Employee> Reports { get; set; } = new List<Employee>();

    // Orders handled by this employee
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    // Many-to-many via EmployeeTerritories (skip-navigation, EF Core 5+)
    public ICollection<Territory> Territories { get; set; } = new List<Territory>();
}
