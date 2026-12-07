
using System;

// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 6, 2026
// Purpose: Represents temporary and contract employees.
// Demonstrates inheritance, constructors, and polymorphism.

public class TemporaryEmployee : Employee
{
    public string StaffingAgency { get; set; } = "";
    public DateTime ContractStart { get; set; }
    public DateTime ContractEnd { get; set; }

    // DEFAULT CONSTRUCTOR
    public TemporaryEmployee() : base()
    {
    }

    // PARAMETERIZED CONSTRUCTOR
    public TemporaryEmployee(
        int employeeId,
        string fullName,
        string department,
        DateTime hireDate,
        ContactInformation contact,
        string staffingAgency,
        DateTime contractStart,
        DateTime contractEnd)
        : base(employeeId, fullName, department, hireDate, contact)
    {
        StaffingAgency = staffingAgency;
        ContractStart = contractStart;
        ContractEnd = contractEnd;
    }

    public override string EmployeeType => "Temporary";

    // POLYMORPHISM: Specialized contract summary.
    public override string GetWorkSummary()
    {
        return $"{FormatSummaryPrefix()} | " +
               $"Staffing Agency: {StaffingAgency} | " +
               $"Contract: {ContractStart:yyyy-MM-dd} " +
               $"to {ContractEnd:yyyy-MM-dd}";
    }
}
