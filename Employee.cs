
using System;

// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 6, 2026
// Purpose: Abstract base class for all employee types.
// Demonstrates abstraction, constructors, and access specifiers.

public abstract class Employee : IEmployeeSummary
{
    // PRIVATE FIELDS: Encapsulated employee information.
    private int _employeeId;
    private string _fullName = "";
    private string _department = "";
    private ContactInformation _contact = new();

    // PUBLIC PROPERTIES: Controlled access to employee information.
    public int EmployeeId
    {
        get => _employeeId;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            _employeeId = value;
        }
    }

    public string FullName
    {
        get => _fullName;
        set => _fullName = value?.Trim() ?? "";
    }

    public string Department
    {
        get => _department;
        set => _department = value?.Trim() ?? "";
    }

    public DateTime HireDate { get; set; }

    // COMPOSITION: An employee has contact information.
    public ContactInformation Contact
    {
        get => _contact;
        set => _contact = value ??
            throw new ArgumentNullException(nameof(value));
    }

    // PROTECTED DEFAULT CONSTRUCTOR.
    protected Employee()
    {
    }

    // PROTECTED PARAMETERIZED CONSTRUCTOR.
    protected Employee(
        int employeeId,
        string fullName,
        string department,
        DateTime hireDate,
        ContactInformation contact)
    {
        EmployeeId = employeeId;
        FullName = fullName;
        Department = department;
        HireDate = hireDate;
        Contact = contact;
    }

    // ABSTRACTION: Derived classes must implement these members.
    public abstract string EmployeeType { get; }

    public abstract string GetWorkSummary();

    // PROTECTED METHOD: Available to derived classes.
    protected string FormatSummaryPrefix()
    {
        return $"{FullName} | {EmployeeType}";
    }
}
