using LinqConsoleLab.EN.Data;

namespace LinqConsoleLab.EN.Exercises;

public sealed class LinqExercises
{
    /// <summary>
    /// Task:
    /// Find all students who live in Warsaw.
    /// Return the index number, full name, and city.
    ///
    /// SQL:
    /// SELECT IndexNumber, FirstName, LastName, City
    /// FROM Students
    /// WHERE City = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Task01_StudentsFromWarsaw()
    {
        var query = from s in UniversityData.Students
            where s.City.Equals("Warsaw")
                select $"{s.IndexNumber}, {s.FirstName}, {s.LastName}, {s.City}";
        return query;
    }

    /// <summary>
    /// Task:
    /// Build a list of all student email addresses.
    /// Use projection so that you do not return whole objects.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Students;
    /// </summary>
    public IEnumerable<string> Task02_StudentEmailAddresses()
    {
        var query = from s in UniversityData.Students
            select $"{s.Email}";
        return query;
    }

    /// <summary>
    /// Task:
    /// Sort students alphabetically by last name and then by first name.
    /// Return the index number and full name.
    ///
    /// SQL:
    /// SELECT IndexNumber, FirstName, LastName
    /// FROM Students
    /// ORDER BY LastName, FirstName;
    /// </summary>
    public IEnumerable<string> Task03_StudentsSortedAlphabetically()
    {
        var query = from s in UniversityData.Students
            orderby s.LastName, s.FirstName
            select $"{s.IndexNumber}, {s.FirstName}, {s.LastName}";
        return query;
    }

    /// <summary>
    /// Task:
    /// Find the first course from the Analytics category.
    /// If such a course does not exist, return a text message.
    ///
    /// SQL:
    /// SELECT TOP 1 Title, StartDate
    /// FROM Courses
    /// WHERE Category = 'Analytics';
    /// </summary>
    public IEnumerable<string> Task04_FirstAnalyticsCourse()
    {
        var query = (from c in UniversityData.Courses
                where c.Category.Equals("Analytics")
                select $"Course: {c.Title} - Start date: {c.StartDate}")
            .FirstOrDefault();
        return query == null
            ? new[] { "Course does not exist" }
            : new[] { query };
    }

    /// <summary>
    /// Task:
    /// Check whether there is at least one inactive enrollment in the data set.
    /// Return one line with a True/False or Yes/No answer.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Enrollments
    ///     WHERE IsActive = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Task05_IsThereAnyInactiveEnrollment()
    {
        bool exists = UniversityData.Enrollments.Any(e => !e.IsActive);
        return new List<string> { exists ? "Yes" : "No" };
    }

    /// <summary>
    /// Task:
    /// Check whether every lecturer has a department assigned.
    /// Use a method that validates the condition for the whole collection.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Department)
    /// THEN 1 ELSE 0 END
    /// FROM Lecturers;
    /// </summary>
    public IEnumerable<string> Task06_DoAllLecturersHaveDepartment()
    {
        bool res = UniversityData.Lecturers.All(l => l.Department != null);
        return new List<string> { res ? "1" : "0" };
    }

    /// <summary>
    /// Task:
    /// Count how many active enrollments exist in the system.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Enrollments
    /// WHERE IsActive = 1;
    /// </summary>
    public IEnumerable<string> Task07_CountActiveEnrollments()
    {
        var activeEns = UniversityData.Enrollments.Where(e => e.IsActive).Count();
        return new List<string> { activeEns.ToString() };
    }

    /// <summary>
    /// Task:
    /// Return a sorted list of distinct student cities.
    ///
    /// SQL:
    /// SELECT DISTINCT City
    /// FROM Students
    /// ORDER BY City;
    /// </summary>
    public IEnumerable<string> Task08_DistinctStudentCities()
    {
        var query = (from s in UniversityData.Students
            orderby s.City
                select $"{s.City}")
            .Distinct();
        return query;
    }

    /// <summary>
    /// Task:
    /// Return the three newest enrollments.
    /// Show the enrollment date, student identifier, and course identifier.
    ///
    /// SQL:
    /// SELECT TOP 3 EnrollmentDate, StudentId, CourseId
    /// FROM Enrollments
    /// ORDER BY EnrollmentDate DESC;
    /// </summary>
    public IEnumerable<string> Task09_ThreeNewestEnrollments()
    {
        var query = (
            from e in UniversityData.Enrollments
            orderby e.EnrollmentDate descending 
            select $" Enr date: {e.EnrollmentDate} | Student ID: {e.StudentId} | Course ID: {e.CourseId}").Take(3);
        return query;
    }

    /// <summary>
    /// Task:
    /// Implement simple pagination for the course list.
    /// Assume a page size of 2 and return the second page of data.
    ///
    /// SQL:
    /// SELECT Title, Category
    /// FROM Courses
    /// ORDER BY Title
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Task10_SecondPageOfCourses()
    {
        var query = 
            (from c in UniversityData.Courses
            orderby c.Title
                select $"Title: {c.Title} | Category: {c.Category}")
            .Skip(2)
            .Take(2);
        return query;
    }

    /// <summary>
    /// Task:
    /// Join students with enrollments by StudentId.
    /// Return the full student name and the enrollment date.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, e.EnrollmentDate
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId;
    /// </summary>
    public IEnumerable<string> Task11_JoinStudentsWithEnrollments()
    {
        var query = from s in UniversityData.Students
            join en in UniversityData.Enrollments
                on s.Id equals en.StudentId
            select $"First name: {s.FirstName} | Last name: {s.LastName} | Enr date: {en.EnrollmentDate}";
        return query;
    }

    /// <summary>
    /// Task:
    /// Prepare all student-course pairs based on enrollments.
    /// Use an approach that flattens the data into a single result sequence.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, c.Title
    /// FROM Enrollments e
    /// JOIN Students s ON s.Id = e.StudentId
    /// JOIN Courses c ON c.Id = e.CourseId;
    /// </summary>
    public IEnumerable<string> Task12_StudentCoursePairs()
    {
        var query =
            from e in UniversityData.Enrollments
            join s in UniversityData.Students on e.StudentId equals s.Id
            join c in UniversityData.Courses on e.CourseId equals c.Id
            select $"{s.FirstName} {s.LastName} {c.Title}";
        return query;
    }

    /// <summary>
    /// Task:
    /// Group enrollments by course and return the course title together with the number of enrollments.
    ///
    /// SQL:
    /// SELECT c.Title, COUNT(*)
    /// FROM Enrollments e
    /// JOIN Courses c ON c.Id = e.CourseId
    /// GROUP BY c.Title;
    /// </summary>
    public IEnumerable<string> Task13_GroupEnrollmentsByCourse()
    {
        var query = from e in UniversityData.Enrollments
            join c in UniversityData.Courses on e.CourseId equals c.Id
            group c by c.Title into courseGroup
            select $"{courseGroup.Key}: {courseGroup.Count()}";
        return query;
    }

    /// <summary>
    /// Task:
    /// Calculate the average final grade for each course.
    /// Ignore records where the final grade is null.
    ///
    /// SQL:
    /// SELECT c.Title, AVG(e.FinalGrade)
    /// FROM Enrollments e
    /// JOIN Courses c ON c.Id = e.CourseId
    /// WHERE e.FinalGrade IS NOT NULL
    /// GROUP BY c.Title;
    /// </summary>
    public IEnumerable<string> Task14_AverageGradePerCourse()
    {
        var query = 
            from e in UniversityData.Enrollments
            where e.FinalGrade != null
            join c in UniversityData.Courses on e.CourseId equals c.Id
            group e.FinalGrade by c.Title into courseGroup
            select $"{courseGroup.Key}: {courseGroup.Average()}";
        return query;
    }

    /// <summary>
    /// Task:
    /// For each lecturer, count how many courses are assigned to that lecturer.
    /// Return the full lecturer name and the course count.
    ///
    /// SQL:
    /// SELECT l.FirstName, l.LastName, COUNT(c.Id)
    /// FROM Lecturers l
    /// LEFT JOIN Courses c ON c.LecturerId = l.Id
    /// GROUP BY l.FirstName, l.LastName;
    /// </summary>
    public IEnumerable<string> Task15_LecturersAndCourseCounts()
    {
        var query = 
            from l in UniversityData.Lecturers
            join c in UniversityData.Courses on l.Id equals c.LecturerId into courseBucket
            select $"{l.FirstName} {l.LastName}: {courseBucket.Count()}";
        return query;
    }

    /// <summary>
    /// Task:
    /// For each student, find the highest final grade.
    /// Skip students who do not have any graded enrollment yet.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, MAX(e.FinalGrade)
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId
    /// WHERE e.FinalGrade IS NOT NULL
    /// GROUP BY s.FirstName, s.LastName;
    /// </summary>
    public IEnumerable<string> Task16_HighestGradePerStudent()
    {
        return UniversityData.Students
            .Join(UniversityData.Enrollments, s => s.Id, en => en.StudentId, (s, en) => new {s,en})
            .Where(x => x.en.FinalGrade != null)
            .GroupBy(x => new { x.s.FirstName, x.s.LastName })
            .Select(x => $"{x.Key.FirstName} {x.Key.LastName} {x.Max(g => g.en.FinalGrade)}");
    }

    /// <summary>
    /// Challenge:
    /// Find students who have more than one active enrollment.
    /// Return the full name and the number of active courses.
    ///
    /// SQL:
    /// SELECT s.FirstName, s.LastName, COUNT(*)
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId
    /// WHERE e.IsActive = 1
    /// GROUP BY s.FirstName, s.LastName
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Challenge01_StudentsWithMoreThanOneActiveCourse()
    {
        return UniversityData.Students
            .Join(UniversityData.Enrollments, s => s.Id, en => en.StudentId, (s, en) => new {s,en})
            .Where(x => x.en.IsActive)
            .GroupBy(x => new { x.s.FirstName, x.s.LastName })
            .Where(x => x.Count() > 1)
            .Select(x => $"{x.Key.FirstName} {x.Key.LastName} {x.Count()}");
    }

    /// <summary>
    /// Challenge:
    /// List the courses that start in April 2026 and do not have any final grades assigned yet.
    ///
    /// SQL:
    /// SELECT c.Title
    /// FROM Courses c
    /// JOIN Enrollments e ON c.Id = e.CourseId
    /// WHERE MONTH(c.StartDate) = 4 AND YEAR(c.StartDate) = 2026
    /// GROUP BY c.Title
    /// HAVING SUM(CASE WHEN e.FinalGrade IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Challenge02_AprilCoursesWithoutFinalGrades()
    {
        var query = from c in UniversityData.Courses
            where c.StartDate.Month == 4 && c.StartDate.Year == 2026
            join e in UniversityData.Enrollments on c.Id equals e.CourseId into courseBucket
            where courseBucket.Any() && courseBucket.All(en => en.FinalGrade == null)
            select $"{c.Title}";
        return query;
    }

    /// <summary>
    /// Challenge:
    /// Calculate the average final grade for every lecturer across all of their courses.
    /// Ignore missing grades but still keep the lecturers in mind as the reporting dimension.
    ///
    /// SQL:
    /// SELECT l.FirstName, l.LastName, AVG(e.FinalGrade)
    /// FROM Lecturers l
    /// LEFT JOIN Courses c ON c.LecturerId = l.Id
    /// LEFT JOIN Enrollments e ON e.CourseId = c.Id
    /// WHERE e.FinalGrade IS NOT NULL
    /// GROUP BY l.FirstName, l.LastName;
    /// </summary>
    public IEnumerable<string> Challenge03_LecturersAndAverageGradeAcrossTheirCourses()
    {
        var query = 
            from l in UniversityData.Lecturers
            join c in UniversityData.Courses on l.Id equals c.LecturerId
            join e in UniversityData.Enrollments on c.Id equals e.CourseId
            where e.FinalGrade != null
            group e.FinalGrade by new { l.FirstName, l.LastName } into g
            select $"{g.Key.FirstName} {g.Key.LastName}: {g.Average()}";
        return query;
    }

    /// <summary>
    /// Challenge:
    /// Show student cities and the number of active enrollments created by students from each city.
    /// Sort the result by the active enrollment count in descending order.
    ///
    /// SQL:
    /// SELECT s.City, COUNT(*)
    /// FROM Students s
    /// JOIN Enrollments e ON s.Id = e.StudentId
    /// WHERE e.IsActive = 1
    /// GROUP BY s.City
    /// ORDER BY COUNT(*) DESC;
    /// </summary>
    public IEnumerable<string> Challenge04_CitiesAndActiveEnrollmentCounts()
    {
        var query = 
            from s in UniversityData.Students
            join en in UniversityData.Enrollments on s.Id equals en.StudentId
            where en.IsActive
            group en by s.City into cityGroup
            orderby cityGroup.Count() descending
            select $"{cityGroup.Key}: {cityGroup.Count()}";
        return query;
    }

    private static NotImplementedException NotImplemented(string methodName)
    {
        return new NotImplementedException(
            $"Complete method {methodName} in Exercises/LinqExercises.cs and run the command again.");
    }
}
