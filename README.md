# Project Document Tracker

A C# console application for tracking the engineering documents on a construction or energy project: drawings, specifications, and submittals. It records each document's revision and review status, calculates when each review is due, flags overdue reviews, and keeps a distribution list of who should receive each type of document. All data is stored in a SQLite database, so it is still there the next time the program runs.

I built this project because document control is part of my work in solar energy infrastructure. Keeping track of which revision is current, what is waiting on review, and who needs a copy is a real, everyday problem on a project site.

## Demo Video

Demo video coming soon.

## Features

- View all documents in a table, with overdue reviews marked with `*`
- View the full details of one document, including who receives it
- Add a new drawing, specification, or submittal
- Submit a new revision of a document
- Review a document: approve it, send it back for revision, or reject it
- View review summaries and overdue documents
- Add, update, and delete distribution list contacts
- Delete documents
- Every change is saved to the database right away

## Object-Oriented Design

| Concept | Where it is used |
|---|---|
| Interface | `IReviewable` defines the review behavior (approve, request revision, reject, review summary, review due date) |
| Abstract class | `Document` is abstract and implements `IReviewable`; it declares abstract members that each document type must provide |
| Inheritance | `Drawing`, `Specification`, and `Submittal` inherit from `Document` |
| Polymorphism | Each document type overrides the review summary, review period, and details; `Submittal` overrides the review due date; the database rebuilds the correct type through a `Document` reference |
| Composition | A `Project` has a list of `Document` objects and a list of `Contact` objects |
| Constructors | Parameterized and chained constructors (`this(...)` and `base(...)`), protected constructors in the abstract class, and a static constructor in `Contact` |
| Access specifiers | Private fields, `private set` properties that can only change through methods, protected members for derived classes, and private helper methods |
| Database (CRUD) | `DocumentDatabase` performs Create, Read, Update, and Delete operations on SQLite tables using parameterized SQL |

## Database

The database file, `DocumentTracker.db`, is created automatically the first time the program runs, and a sample project is added. It has three tables:

- **Projects**: project number, name, and location
- **Documents**: document number, type, title, revision, status, date received, review comments, and the fields specific to each document type
- **Contacts**: contact ID, name, company, role, email, and the document types they receive

## Project Structure

The final version of the application is in the **`Week 4 - Phase 4`** folder. The files in the main folder of the repository are the earlier Phase 3 version (before database support), kept to show how the project developed.

| File | Purpose |
|---|---|
| `Program.cs` | Main application: opens the database and runs the menu |
| `ConsoleUI.cs` | Menu, tables, and input prompts |
| `IReviewable.cs` | Review interface |
| `Document.cs` | Abstract base class for all documents |
| `Drawing.cs`, `Specification.cs`, `Submittal.cs` | Document types |
| `Contact.cs` | Distribution list contact |
| `Project.cs` | Project that holds the documents and contacts |
| `DocumentDatabase.cs` | All SQLite database operations |

## How to Run

1. Install the [.NET SDK](https://dotnet.microsoft.com/download).
2. Open a terminal in the `Week 4 - Phase 4` folder.
3. Run `dotnet run`. The SQLite package is listed in the project file and is downloaded automatically the first time.

---

# Project Summary

## Project Name: Project Document Tracker

## Project Description
Project Document Tracker is a C# console application that helps a project team keep control of its engineering documents. It tracks drawings, specifications, and submittals, their current revision and review status, when each review is due, and who should receive each type of document. The application demonstrates object-oriented programming in C#, including interfaces, abstract classes, inheritance, polymorphism, composition, constructors, and access specifiers, and it stores all of its data in a SQLite database.

## Project Tasks
- **Task 1: Set up the development environment**
  - Install the .NET SDK and Visual Studio Code with C# support
  - Create the GitHub repository and add the instructor as a collaborator
- **Task 2: Write the project proposal**
  - Choose a realistic problem from my field (document control)
  - Describe how the user will interact with the application
- **Task 3: Design the application**
  - Create a UML class diagram showing the interface, abstract class, derived classes, and composition
  - Design the database tables with an entity relationship diagram
- **Task 4: Implement the classes**
  - Build the interface, abstract class, and document types
  - Add constructors and access specifiers that protect each object's data
  - Build the console menu and input validation
- **Task 5: Add database support**
  - Create the SQLite tables
  - Implement Create, Read, Update, and Delete operations with parameterized SQL
  - Save every change from the menu right away
- **Task 6: Test the application**
  - Test each menu option, including invalid input
  - Restart the program to confirm changes were saved to the database
- **Task 7: Document and deliver the project**
  - Add header and inline comments to every file
  - Write this README, record a demo video, and tag the final release on GitHub

## Project Skills Learned
- Object-oriented design with interfaces, abstract classes, inheritance, polymorphism, and composition
- Using constructors and access specifiers to protect an object's data
- Designing a project with UML class diagrams and entity relationship diagrams
- SQLite database design and CRUD operations from C#
- Writing parameterized SQL to keep queries safe
- Version control and releases with GitHub
- Writing code documentation

## Language Used
- **C#** (.NET 10): For the application and all of its classes
- **SQLite** (System.Data.SQLite): For data storage

## Development Process Used
- **Iterative development**: The project was built in weekly phases (proposal, design, class implementation, database implementation, and final delivery), with each phase building on the last and adjusted based on instructor feedback.

## Notes
- Requires the .NET SDK. Run `dotnet run` in the `Week 4 - Phase 4` folder; the NuGet package is restored automatically.
  - System.Data.SQLite 1.0.116
- Delete `DocumentTracker.db` to start over with the sample data.
- The program may show NU1902 to NU1904 warnings about the System.Data.SQLite package version. These are warnings only and do not affect the program.

## Link to Project
[Project Document Tracker Repository](https://github.com/LettiziaDdL/DocumentTracker)
