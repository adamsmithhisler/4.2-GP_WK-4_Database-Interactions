
// Author: Adam Smithhisler
// Course: SDC320L
// Date: December 6, 2026
// Purpose: SQLite database storage and CRUD operations.
// Demonstrates persistent storage and parameterized SQL.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;

public sealed class EmployeeDatabase
{
    // PRIVATE: Database connections are managed internally.
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public EmployeeDatabase()
    {
        DatabasePath = Path.Combine(
            Environment.CurrentDirectory, "employees.db");

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath
        }.ToString();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    // DATABASE INITIALIZATION:
    // Creates the table and seeds a new database with sample records.
    public void Initialize()
    {
        bool newDatabase = !File.Exists(DatabasePath);

        using (SqliteConnection connection = OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    EmployeeId      INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeType    TEXT NOT NULL CHECK
                        (EmployeeType IN ('Administrative', 'Shop Floor', 'Temporary')),
                    FullName        TEXT NOT NULL,
                    Department      TEXT NOT NULL,
                    HireDate        TEXT NOT NULL,
                    Phone           TEXT NOT NULL,
                    Email           TEXT NOT NULL,
                    JobTitle        TEXT,
                    OfficeLocation  TEXT,
                    AnnualSalary    TEXT,
                    WorkShift       TEXT,
                    ProductionArea  TEXT,
                    HourlyRate      TEXT,
                    StaffingAgency  TEXT,
                    ContractStart   TEXT,
                    ContractEnd     TEXT
                );";

            command.ExecuteNonQuery();
        }

        if (!newDatabase)
            return;

        // SAMPLE EMPLOYEES:
        // Parameterized constructors from Week 3.
        AddEmployee(new AdministrativeEmployee(
            1001,
            "Sarah Miller",
            "Production Planning",
            new DateTime(2020, 4, 14),
            new ContactInformation(
                "402-555-0101",
                "sarah@example.com"),
            "Production Planner",
            "Office A-201",
            73500m));

        AddEmployee(new ShopFloorEmployee(
            1002,
            "James Wilson",
            "Fabrication",
            new DateTime(2022, 7, 19),
            new ContactInformation(
                "402-555-0102",
                "james@example.com"),
            "First Shift",
            "Laser Cutting",
            28.50m));

        AddEmployee(new TemporaryEmployee(
            1003,
            "Michael Davis",
            "Assembly",
            new DateTime(2026, 10, 1),
            new ContactInformation(
                "402-555-0103",
                "michael@example.com"),
            "Premier Staffing",
            new DateTime(2026, 10, 1),
            new DateTime(2027, 1, 31)));
    }

    // CREATE: Add employee information to SQLite.
    public int AddEmployee(Employee employee)
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO Employees (
                EmployeeId, EmployeeType, FullName, Department,
                HireDate, Phone, Email, JobTitle, OfficeLocation,
                AnnualSalary, WorkShift, ProductionArea, HourlyRate,
                StaffingAgency, ContractStart, ContractEnd
            ) VALUES (
                $id, $type, $name, $department,
                $hire, $phone, $email, $job, $office,
                $salary, $shift, $area, $rate,
                $agency, $start, $end
            );";

        AddParameters(command, employee);
        command.ExecuteNonQuery();

        using SqliteCommand idCommand = connection.CreateCommand();
        idCommand.CommandText = "SELECT last_insert_rowid();";

        int newId = checked(
            (int)(long)idCommand.ExecuteScalar()!);

        employee.EmployeeId = newId;

        return newId;
    }

    // READ: Retrieve all employee records.
    public List<Employee> GetAllEmployees()
    {
        return QueryEmployees(
            "SELECT * FROM Employees ORDER BY EmployeeId;");
    }

    // READ: Retrieve one employee by ID.
    public Employee? GetEmployeeById(int id)
    {
        List<Employee> results = QueryEmployees(
            "SELECT * FROM Employees WHERE EmployeeId = $value;",
            id);

        return results.Count == 0 ? null : results[0];
    }

    // READ: Filter employees by category.
    public List<Employee> GetEmployeesByType(string type)
    {
        return QueryEmployees(
            "SELECT * FROM Employees " +
            "WHERE EmployeeType = $value ORDER BY EmployeeId;",
            type);
    }

    // UPDATE: Save changes to employee information.
    public bool UpdateEmployee(Employee employee)
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE Employees SET
                EmployeeType=$type,
                FullName=$name,
                Department=$department,
                HireDate=$hire,
                Phone=$phone,
                Email=$email,
                JobTitle=$job,
                OfficeLocation=$office,
                AnnualSalary=$salary,
                WorkShift=$shift,
                ProductionArea=$area,
                HourlyRate=$rate,
                StaffingAgency=$agency,
                ContractStart=$start,
                ContractEnd=$end
            WHERE EmployeeId=$id;";

        AddParameters(command, employee);

        return command.ExecuteNonQuery() == 1;
    }

    // DELETE: Remove employee information from SQLite.
    public bool DeleteEmployee(int id)
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Employees WHERE EmployeeId = $id;";

        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() == 1;
    }

    // INTERNAL DATABASE QUERY:
    // Executes SQL queries and builds employee objects.
    private List<Employee> QueryEmployees(
        string sql, object? value = null)
    {
        var employees = new List<Employee>();

        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = sql;

        if (value != null)
            command.Parameters.AddWithValue("$value", value);

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            employees.Add(ReadEmployee(reader));
        }

        return employees;
    }

    // POLYMORPHISM:
    // Reconstructs the appropriate derived employee class.
    private static Employee ReadEmployee(SqliteDataReader reader)
    {
        int id = reader.GetInt32(
            reader.GetOrdinal("EmployeeId"));

        string type = reader.GetString(
            reader.GetOrdinal("EmployeeType"));

        string name = reader.GetString(
            reader.GetOrdinal("FullName"));

        string department = reader.GetString(
            reader.GetOrdinal("Department"));

        DateTime hireDate = ParseDate(
            reader.GetString(reader.GetOrdinal("HireDate")));

        var contact = new ContactInformation(
            reader.GetString(reader.GetOrdinal("Phone")),
            reader.GetString(reader.GetOrdinal("Email")));

        return type switch
        {
            "Administrative" => new AdministrativeEmployee(
                id, name, department, hireDate, contact,
                OptionalText(reader, "JobTitle"),
                OptionalText(reader, "OfficeLocation"),
                OptionalMoney(reader, "AnnualSalary")),

            "Shop Floor" => new ShopFloorEmployee(
                id, name, department, hireDate, contact,
                OptionalText(reader, "WorkShift"),
                OptionalText(reader, "ProductionArea"),
                OptionalMoney(reader, "HourlyRate")),

            "Temporary" => new TemporaryEmployee(
                id, name, department, hireDate, contact,
                OptionalText(reader, "StaffingAgency"),
                ParseDate(OptionalText(reader, "ContractStart")),
                ParseDate(OptionalText(reader, "ContractEnd"))),

            _ => throw new InvalidDataException(
                "Unknown employee type: " + type)
        };
    }

    // PARAMETERIZED SQL:
    // SQL parameters prevent input from being inserted
    // directly into the command text.
    private static void AddParameters(
        SqliteCommand command, Employee employee)
    {
        command.Parameters.AddWithValue(
            "$id",
            employee.EmployeeId == 0
                ? DBNull.Value
                : (object)employee.EmployeeId);

        command.Parameters.AddWithValue(
            "$type", employee.EmployeeType);

        command.Parameters.AddWithValue(
            "$name", employee.FullName);

        command.Parameters.AddWithValue(
            "$department", employee.Department);

        command.Parameters.AddWithValue(
            "$hire", DateText(employee.HireDate));

        command.Parameters.AddWithValue(
            "$phone", employee.Contact.Phone);

        command.Parameters.AddWithValue(
            "$email", employee.Contact.Email);

        command.Parameters.AddWithValue(
            "$job", DbText(
                (employee as AdministrativeEmployee)?.JobTitle));

        command.Parameters.AddWithValue(
            "$office", DbText(
                (employee as AdministrativeEmployee)?.OfficeLocation));

        command.Parameters.AddWithValue(
            "$salary", DbMoney(
                (employee as AdministrativeEmployee)?.AnnualSalary));

        command.Parameters.AddWithValue(
            "$shift", DbText(
                (employee as ShopFloorEmployee)?.WorkShift));

        command.Parameters.AddWithValue(
            "$area", DbText(
                (employee as ShopFloorEmployee)?.ProductionArea));

        command.Parameters.AddWithValue(
            "$rate", DbMoney(
                (employee as ShopFloorEmployee)?.HourlyRate));

        command.Parameters.AddWithValue(
            "$agency", DbText(
                (employee as TemporaryEmployee)?.StaffingAgency));

        command.Parameters.AddWithValue(
            "$start", DbDate(
                (employee as TemporaryEmployee)?.ContractStart));

        command.Parameters.AddWithValue(
            "$end", DbDate(
                (employee as TemporaryEmployee)?.ContractEnd));
    }

    private static string DateText(DateTime value)
    {
        return value.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static DateTime ParseDate(string value)
    {
        return DateTime.ParseExact(
            value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static object DbText(string? value)
    {
        return value is null ? DBNull.Value : value;
    }

    // Decimal money amounts are stored as invariant text.
    private static object DbMoney(decimal? value)
    {
        return value.HasValue
            ? value.Value.ToString(CultureInfo.InvariantCulture)
            : DBNull.Value;
    }

    private static object DbDate(DateTime? value)
    {
        return value.HasValue
            ? DateText(value.Value)
            : DBNull.Value;
    }

    private static string OptionalText(
        SqliteDataReader reader, string column)
    {
        int index = reader.GetOrdinal(column);

        return reader.IsDBNull(index)
            ? ""
            : reader.GetString(index);
    }

    private static decimal OptionalMoney(
        SqliteDataReader reader, string column)
    {
        string value = OptionalText(reader, column);

        return value.Length == 0
            ? 0m
            : decimal.Parse(
                value, CultureInfo.InvariantCulture);
    }
}
