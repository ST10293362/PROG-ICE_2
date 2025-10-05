using System;
using System.Collections.Generic;
using System.Linq;

namespace PROG_ICE_2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Set console colors for better presentation
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# Console Application: Dictionaries and Sets Demo ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            
            // Task 1: Working with Dictionaries
            Task1_DictionaryOperations();
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("════════════════════════════════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
            
            // Task 3: Working with Sets
            Task3_HashSetOperations();
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("════════════════════════════════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
            
            // Task 4: Set Operations
            Task4_SetOperations();
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    Application Completed Successfully!       ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.Write("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Task 1: Working with Dictionaries
        /// Demonstrates Dictionary operations with student data
        /// </summary>
        static void Task1_DictionaryOperations()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                    TASK 1: WORKING WITH DICTIONARIES        │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine();
            
            // Create and populate dictionary with student information
            Dictionary<int, string> students = new Dictionary<int, string>
            {
                { 1001, "Alice Johnson" },
                { 1002, "Bob Smith" },
                { 1003, "Carol Davis" },
                { 1004, "David Wilson" },
                { 1005, "Emma Brown" }
            };

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("📚 Initial Student Dictionary:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            DisplayStudents(students);
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Add a new entry
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("➕ Adding new student (ID: 1006, Name: Frank Miller)...");
            Console.ResetColor();
            students.Add(1006, "Frank Miller");
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            DisplayStudents(students);
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Remove an existing entry
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("➖ Removing student with ID 1003...");
            Console.ResetColor();
            try
            {
                students.Remove(1003);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅ Student with ID 1003 removed successfully.");
                Console.ResetColor();
                Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
                DisplayStudents(students);
                Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Error removing student: {ex.Message}");
                Console.ResetColor();
            }

            // Search for a student by ID
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("🔍 Searching for student with ID 1002...");
            Console.ResetColor();
            if (students.TryGetValue(1002, out string? foundStudent))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✅ Found: Student ID: 1002, Name: {foundStudent}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Student with ID 1002 not found.");
                Console.ResetColor();
            }

            // Display total number of students
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"📊 Total number of students in dictionary: {students.Count}");
            Console.ResetColor();
        }

        /// <summary>
        /// Helper method to display all students in the dictionary
        /// </summary>
        static void DisplayStudents(Dictionary<int, string> students)
        {
            foreach (var student in students)
            {
                Console.WriteLine($"│ Student ID: {student.Key,-6} │ Name: {student.Value,-20} │");
            }
        }

        /// <summary>
        /// Task 3: Working with Sets
        /// Demonstrates HashSet operations with course codes
        /// </summary>
        static void Task3_HashSetOperations()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                      TASK 3: WORKING WITH SETS             │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine();

            // Create HashSet to store unique course codes
            HashSet<string> courseCodes = new HashSet<string>();

            // Add course codes (ensuring no duplicates)
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("📝 Adding course codes...");
            Console.ResetColor();
            string[] courses = { "MATH101", "CS102", "ENG103", "PHYS104", "CHEM105" };
            
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            foreach (string course in courses)
            {
                courseCodes.Add(course);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"│ ✅ Added: {course,-50} │");
                Console.ResetColor();
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Attempt to add duplicate course code
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("🔄 Attempting to add duplicate course code 'MATH101'...");
            Console.ResetColor();
            bool added = courseCodes.Add("MATH101");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Duplicate 'MATH101' added: {added} (should be False)");
            Console.ResetColor();

            // Display all stored course codes
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("📋 All stored course codes:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            foreach (string course in courseCodes.OrderBy(c => c))
            {
                Console.WriteLine($"│ • {course,-55} │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Display total number of unique courses
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"📊 Total number of unique courses: {courseCodes.Count}");
            Console.ResetColor();
        }

        /// <summary>
        /// Task 4: Set Operations
        /// Demonstrates mathematical set operations on HashSets
        /// </summary>
        static void Task4_SetOperations()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                        TASK 4: SET OPERATIONS               │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
            Console.ResetColor();
            Console.WriteLine();

            // Create two HashSets for Math and Science classes
            HashSet<string> mathClass = new HashSet<string>
            {
                "Alice Johnson",
                "Bob Smith",
                "Carol Davis",
                "David Wilson",
                "Emma Brown"
            };

            HashSet<string> scienceClass = new HashSet<string>
            {
                "Bob Smith",
                "Carol Davis",
                "Frank Miller",
                "Grace Lee",
                "Henry Taylor"
            };

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("🔢 Math Class Students:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            foreach (string student in mathClass.OrderBy(s => s))
            {
                Console.WriteLine($"│ • {student,-55} │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🔬 Science Class Students:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            foreach (string student in scienceClass.OrderBy(s => s))
            {
                Console.WriteLine($"│ • {student,-55} │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Perform set operations
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                    SET OPERATIONS RESULTS                   │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
            Console.ResetColor();

            // Intersection: Students in both Math and Science
            HashSet<string> intersection = new HashSet<string>(mathClass);
            intersection.IntersectWith(scienceClass);
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("🔗 Students in both Math and Science:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            if (intersection.Count > 0)
            {
                foreach (string student in intersection.OrderBy(s => s))
                {
                    Console.WriteLine($"│ • {student,-55} │");
                }
            }
            else
            {
                Console.WriteLine("│ No students found in both classes.                      │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Difference: Students only in Math
            HashSet<string> mathOnly = new HashSet<string>(mathClass);
            mathOnly.ExceptWith(scienceClass);
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("📐 Students only in Math:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            if (mathOnly.Count > 0)
            {
                foreach (string student in mathOnly.OrderBy(s => s))
                {
                    Console.WriteLine($"│ • {student,-55} │");
                }
            }
            else
            {
                Console.WriteLine("│ No students found only in Math class.                   │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Union: All students combined (no duplicates)
            HashSet<string> allStudents = new HashSet<string>(mathClass);
            allStudents.UnionWith(scienceClass);
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("🎓 All Students (Union):");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            foreach (string student in allStudents.OrderBy(s => s))
            {
                Console.WriteLine($"│ • {student,-55} │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

            // Display counts for verification
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("📊 Summary:");
            Console.ResetColor();
            Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine($"│ Math class: {mathClass.Count,-2} students                                    │");
            Console.WriteLine($"│ Science class: {scienceClass.Count,-2} students                                │");
            Console.WriteLine($"│ Students in both: {intersection.Count,-2}                                    │");
            Console.WriteLine($"│ Students only in Math: {mathOnly.Count,-2}                                │");
            Console.WriteLine($"│ Total unique students: {allStudents.Count,-2}                                │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        }
    }
}
