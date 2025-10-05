# C# Console Application: Dictionaries and Sets Demo

## Overview

This C# Console Application demonstrates the use of Dictionaries and Sets (HashSet) to manage and process student-related data. The application is built using .NET 8.0 and Visual Studio, showcasing fundamental data structure operations with clear, formatted console output.

## Project Structure

```
PROG ICE 2/
├── Program.cs          # Main application file with all task implementations
├── PROG ICE 2.csproj   # Project configuration file
└── README.md           # This documentation file
```

## Features

- **Task 1**: Dictionary operations with student data management
- **Task 3**: HashSet operations for unique course code storage
- **Task 4**: Mathematical set operations (Union, Intersection, Difference)
- Exception handling for robust operation
- Clear console formatting with separators and headings
- Comprehensive documentation with XML comments

## Requirements

- .NET 8.0 SDK or later
- Visual Studio 2022 or Visual Studio Code
- Windows, macOS, or Linux operating system

## How to Run

1. **Using Visual Studio:**
   - Open the `PROG ICE 2.sln` solution file
   - Press F5 or click "Start Debugging"

2. **Using Command Line:**
   ```bash
   cd "PROG ICE 2"
   dotnet build
   dotnet run
   ```

## Task Implementations

### Task 1 — Working with Dictionaries

**Objective:** Implement a Dictionary to store and display student information.

**Implementation Details:**
- Created `Dictionary<int, string>` where:
  - Key: Student ID (integer)
  - Value: Student Name (string)
- Populated with 5 initial students
- Demonstrates all required operations:
  - Add new entry
  - Remove existing entry
  - Search by ID using `TryGetValue`
  - Display total count

**Key Features:**
- Exception handling for removal operations
- Clear formatting of key-value pairs
- Nullable reference type handling

**Screenshot Placeholder:**
```
[SCREENSHOT: Task 1 - Dictionary Operations Output]
- Shows initial student dictionary
- Demonstrates adding new student
- Shows removal of student ID 1003
- Displays search result for student ID 1002
- Shows final count of students
```

### Task 3 — Working with Sets

**Objective:** Use a HashSet to store unique course codes.

**Implementation Details:**
- Created `HashSet<string>` for course codes
- Added 5 unique course codes: MATH101, CS102, ENG103, PHYS104, CHEM105
- Demonstrated automatic duplicate prevention
- Displayed all stored codes and total count

**Key Features:**
- Automatic duplicate detection and prevention
- Clear demonstration of HashSet uniqueness property
- Formatted output with bullet points

**Screenshot Placeholder:**
```
[SCREENSHOT: Task 3 - HashSet Operations Output]
- Shows addition of 5 course codes
- Demonstrates failed attempt to add duplicate 'MATH101'
- Displays all unique course codes
- Shows total count of unique courses
```

### Task 4 — Set Operations

**Objective:** Demonstrate mathematical set operations on HashSets.

**Implementation Details:**
- Created two HashSets:
  - `MathClass`: 5 students (Alice Johnson, Bob Smith, Carol Davis, David Wilson, Emma Brown)
  - `ScienceClass`: 5 students (Bob Smith, Carol Davis, Frank Miller, Grace Lee, Henry Taylor)
- Performed three set operations:
  - **Intersection**: Students in both classes (2 students)
  - **Difference**: Students only in Math (3 students)
  - **Union**: All unique students (8 students)

**Key Features:**
- Overlapping student names for meaningful operations
- Clear headings for each operation result
- Summary with counts for verification
- Alphabetical sorting for union results

**Screenshot Placeholder:**
```
[SCREENSHOT: Task 4 - Set Operations Output]
- Shows Math and Science class student lists
- Displays intersection results (students in both)
- Shows difference results (students only in Math)
- Displays union results (all unique students)
- Shows summary with counts
```

## Code Quality Features

### Exception Handling
- Try-catch blocks for dictionary operations
- Safe removal operations with error messages
- Nullable reference type handling

### Code Organization
- Separate methods for each task
- Helper methods for common operations
- XML documentation comments
- Clear variable naming conventions

### Output Formatting
- Consistent separators and headings
- Bullet points for lists
- Clear section divisions
- Summary information for verification

## Technical Specifications

- **Framework**: .NET 8.0
- **Language**: C# 12.0
- **Target Platform**: Cross-platform (Windows, macOS, Linux)
- **Dependencies**: None (uses only .NET standard libraries)
- **Build Status**: ✅ Compiles without warnings or errors

## Sample Output Structure

```
=== C# Console Application: Dictionaries and Sets Demo ===

TASK 1: WORKING WITH DICTIONARIES
----------------------------------------
[Dictionary operations output]

============================================================

TASK 3: WORKING WITH SETS
----------------------------------------
[HashSet operations output]

============================================================

TASK 4: SET OPERATIONS
----------------------------------------
[Set operations output]

Press any key to exit...
```

## Educational Value

This application demonstrates:
- **Dictionary Operations**: Key-value pair management, CRUD operations
- **HashSet Properties**: Uniqueness, automatic duplicate prevention
- **Set Theory**: Mathematical operations on collections
- **C# Best Practices**: Exception handling, nullable types, code organization
- **Console Application Development**: User interface design, output formatting

## Future Enhancements

Potential improvements could include:
- Interactive menu system for user input
- File I/O for persistent data storage
- Additional set operations (symmetric difference, subset checking)
- Unit tests for validation
- Configuration file for customizable data

## Author

Developed as part of PROG ICE 2 - Programming Fundamentals course.

## License

This project is created for educational purposes.

---

**Note**: This README includes placeholders for screenshots of each task's output. Replace the placeholder text with actual screenshots of the console output when running the application.
