
using System;
using System.Collections.Generic;
using System.Linq;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1 - Filter
        // Find all Computer Science students.
        var csStudents = studentService.FilterData();

        foreach (var student in csStudents)
        {
            Console.WriteLine(
                $"{student.Id} | {student.Name} | {student.Department} | {student.GPA}");
        }

        Console.WriteLine("\n--- Pagination ---");

        var paginatedStudents = studentService.Pagination();

        foreach (var student in paginatedStudents)
        {
            Console.WriteLine($"{student.Name} - {student.GPA}");
        }

        // Query 8 - SafeSingleRetrieval
        Console.WriteLine("\n--- Safe Single Retrieval ---");

        var firstStudent = studentService.SafeSingleTimeRetrival();

        Console.WriteLine(firstStudent?.Name ?? "No student found!");

        // Query 9 - UniqueIdLookUp
        Console.WriteLine("\n--- Unique ID Lookup ---");

        var studentById = studentService.UniqueIdLookUp();

        Console.WriteLine(studentById?.Name ?? "Student not found!");

        // Query 10 - Checking Conditions
        Console.WriteLine("\n--- Checking Conditions ---");

        var conditions = studentService.CheckingConditions();

        Console.WriteLine($"Has Low GPA: {conditions.hasLowGpa}");
        Console.WriteLine($"All Are Adults: {conditions.isAllAreAdults}");

        // Query 11 - Basic Aggregations
        Console.WriteLine("\n--- Basic Aggregations ---");

        var aggregation = studentService.BasicAggrigations();

        Console.WriteLine($"Total CS Students: {aggregation.totalCsStudents}");
        Console.WriteLine($"Average GPA: {aggregation.averageGpa:F2}");
        Console.WriteLine($"Highest GPA: {aggregation.highestGpa}");

        // Query 12 - Remove Duplicates
        Console.WriteLine("\n--- Remove Duplicates ---");

        var departments = studentService.RemoveDuplicates();

        foreach (var department in departments)
        {
            Console.WriteLine(department);
        }

        // Query 13 - Grouping Data
        Console.WriteLine("\n--- Grouping Data ---");

        var groupingData = studentService.GroupingData();

        foreach (var group in groupingData)
        {
            Console.WriteLine(
                $"{group.Department} | Count: {group.StudentCount} | Average GPA: {group.AverageGPA}");
        }

        // Query 14 - Inner Join
        Console.WriteLine("\n--- Inner Join ---");

        var joinedData = studentService.InnerJoin();

        foreach (var item in joinedData)
        {
            Console.WriteLine($"{item.StudentName} | {item.CourseName}");
        }

        // Query 15 - Flattening Nested Collections
        Console.WriteLine("\n--- Flattening Nested Collections ---");

        var skills = studentService.FlattingNestedCollections();

        foreach (var skill in skills)
        {
            Console.WriteLine(skill);
        }
    }
}

// Query 13 - Grouping Data DTO
public record StudentGroupingData(
    string Department,
    int StudentCount,
    decimal AverageGPA);

public class StudentService
{
    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA);

    public record CourseEnrollment(
        int StudentId,
        string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav", "CS", 20, 8.9),
            new(2, "Priya", "CS", 21, 9.4),
            new(3, "Rohan", "ECE", 22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS", 23, 6.5),
            new(6, "Neha", "ECE", 21, 8.9),
            new(7, "Kabir", "MECH", 22, 7.8)
        ];
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    public List<Student> FilterData()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    // Query 7 - Pagination
    public List<Student> Pagination()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }

    // Query 8 - SafeSingleRetrieval
    /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
    public Student? SafeSingleTimeRetrival()
    {
        var students = GetStudents();

        return students.FirstOrDefault(
            s => s.Department == "CIVIL");
    }

    /// <summary>
    /// query 9
    /// </summary>
    /// <returns></returns>
    public Student? UniqueIdLookUp()
    {
        var students = GetStudents();

        return students.SingleOrDefault(s => s.Id == 2);
    }

    // Query 10 - Checking Conditions (Any and All)
    // Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values</returns>
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);
        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }

    /// <summary>
    /// Query 11 - Basic Aggregations (Count, Average, Max, Min)
    /// </summary>
    /// <returns>Tuple values</returns>
    public (int totalCsStudents, double averageGpa, double highestGpa) BasicAggrigations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");
        double avgGpa = students.Average(s => s.GPA);
        double highestGpa = students.Max(s => s.GPA);

        return (csCount, avgGpa, highestGpa);
    }

    /// <summary>
    /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
    /// Goal: List all unique departments offered.
    /// </summary>
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return [.. students.Select(s => s.Department).Distinct()];
        // Or in modern .NET:
        // return students.DistinctBy(s => s.Department);
    }

    /// <summary>
    /// Query 13 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate the average GPA per department.
    /// </summary>
    /// <returns></returns>
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return [.. students.GroupBy(s => s.Department)
                           .Select(group => new StudentGroupingData(
                                group.Key,
                                group.Count(),
                                Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
                           ))];
    }

    // global declaration
    public record StudentCourse(string StudentName, string CourseName);

    // Method
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        // return students.Join(
        //         enrollments,
        //         student => student.Id,
        //         enrollment => enrollment.StudentId,
        //         (student, enrollment) => new
        //         {
        //             student.Name,
        //             enrollment.CourseName
        //         }).ToList();

        return [.. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
    }

    /// <summary>
    /// Query 15 - Flattening Nested Collections (SelectMany)
    /// </summary>
    /// <returns>List of unique string</returns>
    public List<string> FlattingNestedCollections()
    {
        var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new() { "C#", "SQL" }),
            ("Priya", new() { "Python", "C#", "Docker" })
        };

        // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
        return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
    }
}
