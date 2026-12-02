/*******************************************************************
 * Name: Lettizia Diaz de Leon
 * Date: 12/01/2026
 * Assignment: SDC320 Course Project - Week 4 (Phase 4)
 *
 * Purpose: DocumentDatabase handles every interaction with the SQLite
 * database, using the System.Data.SQLite library. It creates the
 * Projects, Documents, and Contacts tables if they don't exist, loads a
 * whole project (with its documents and contacts) from the database, and
 * performs all CRUD (Create, Read, Update, Delete) operations on the
 * Documents and Contacts tables. No other class talks to the database.
 *
 * All values are passed to SQL as parameters instead of being typed into
 * the SQL text, so a title with an apostrophe (like "Owner's Review")
 * can't break a query. Dates are stored as TEXT in yyyy-MM-dd format.
*/
using System.Data.SQLite;
using System.Globalization;

public class DocumentDatabase
{
    //ACCESS SPECIFIERS: the connection string and the date format are
    //private because only this class needs to know how the database is
    //reached and how dates are stored
    private readonly string m_connectionString;
    private const string DATE_FORMAT = "yyyy-MM-dd";

    //CONSTRUCTOR: builds the connection string for the database file.
    //SQLite creates the file the first time a connection is opened.
    public DocumentDatabase(string dbFile)
    {
        m_connectionString = "Data Source=" + dbFile;
    }

    //Opens a connection and turns on foreign key checking, which SQLite
    //leaves off unless each connection asks for it
    private SQLiteConnection Connect()
    {
        SQLiteConnection conn = new SQLiteConnection(m_connectionString);
        conn.Open();
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
        }
        return conn;
    }

    //Creates all three tables if they don't already exist
    public void CreateTables()
    {
        string sql =
            "CREATE TABLE IF NOT EXISTS Projects (\n"
            + "   ProjectNumber TEXT PRIMARY KEY\n"
            + "   ,Name TEXT NOT NULL\n"
            + "   ,Location TEXT);\n"
            + "CREATE TABLE IF NOT EXISTS Documents (\n"
            + "   DocNumber TEXT PRIMARY KEY\n"
            + "   ,ProjectNumber TEXT NOT NULL REFERENCES Projects(ProjectNumber)\n"
            + "   ,DocType TEXT NOT NULL\n"
            + "   ,Title TEXT NOT NULL\n"
            + "   ,Revision TEXT NOT NULL\n"
            + "   ,Status TEXT NOT NULL\n"
            + "   ,DateReceived TEXT NOT NULL\n"
            + "   ,ReviewComments TEXT\n"
            + "   ,Discipline TEXT\n"
            + "   ,SheetNumber TEXT\n"
            + "   ,SectionNumber TEXT\n"
            + "   ,Division TEXT\n"
            + "   ,Contractor TEXT\n"
            + "   ,ResponseDue TEXT);\n"
            + "CREATE TABLE IF NOT EXISTS Contacts (\n"
            + "   ContactId INTEGER PRIMARY KEY AUTOINCREMENT\n"
            + "   ,ProjectNumber TEXT NOT NULL REFERENCES Projects(ProjectNumber)\n"
            + "   ,Name TEXT NOT NULL\n"
            + "   ,Company TEXT\n"
            + "   ,Role TEXT\n"
            + "   ,Email TEXT\n"
            + "   ,ReceivesTypes TEXT NOT NULL);";

        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }

    //---------------------------------------------------------------
    // Projects
    //---------------------------------------------------------------

    //CREATE: saves the project row (if it isn't already there) along with
    //all of its documents and contacts. Used the first time the program
    //runs, to store the sample project.
    public void SaveProject(Project project)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText =
                "INSERT OR IGNORE INTO Projects(ProjectNumber, Name, Location) "
                + "VALUES(@number, @name, @location)";
            cmd.Parameters.AddWithValue("@number", project.ProjectNumber);
            cmd.Parameters.AddWithValue("@name", project.Name);
            cmd.Parameters.AddWithValue("@location", project.Location);
            cmd.ExecuteNonQuery();
        }

        foreach (Document doc in project.Documents)
        {
            InsertDocument(doc, project.ProjectNumber);
        }
        foreach (Contact contact in project.DistributionList)
        {
            InsertContact(contact, project.ProjectNumber);
        }
    }

    //READ: rebuilds a Project with all of its documents and contacts.
    //Returns null if the project isn't in the database yet.
    public Project? LoadProject(string projectNumber)
    {
        Project? project = null;

        using (SQLiteConnection conn = Connect())
        {
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT ProjectNumber, Name, Location FROM Projects "
                    + "WHERE ProjectNumber = @number";
                cmd.Parameters.AddWithValue("@number", projectNumber);
                using (SQLiteDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        project = new Project(rdr.GetString(0), rdr.GetString(1),
                            ReadText(rdr, 2));
                    }
                }
            }

            if (project == null)
            {
                return null;
            }

            //COMPOSITION: the project is rebuilt from its parts
            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT DocNumber, DocType, Title, Revision, Status, DateReceived, "
                    + "ReviewComments, Discipline, SheetNumber, SectionNumber, Division, "
                    + "Contractor, ResponseDue FROM Documents "
                    + "WHERE ProjectNumber = @number ORDER BY rowid";
                cmd.Parameters.AddWithValue("@number", projectNumber);
                using (SQLiteDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        project.AddDocument(ReadDocument(rdr));
                    }
                }
            }

            using (SQLiteCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    "SELECT ContactId, Name, Company, Role, Email, ReceivesTypes "
                    + "FROM Contacts WHERE ProjectNumber = @number ORDER BY ContactId";
                cmd.Parameters.AddWithValue("@number", projectNumber);
                using (SQLiteDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        //Uses Contact's ID constructor, which also keeps the
                        //ID counter ahead of the saved IDs
                        project.AddContact(new Contact(rdr.GetInt32(0),
                            rdr.GetString(1), ReadText(rdr, 2), ReadText(rdr, 3),
                            ReadText(rdr, 4), rdr.GetString(5)));
                    }
                }
            }
        }

        return project;
    }

    //---------------------------------------------------------------
    // Documents
    //---------------------------------------------------------------

    //CREATE
    public void InsertDocument(Document doc, string projectNumber)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText =
                "INSERT INTO Documents(DocNumber, ProjectNumber, DocType, Title, "
                + "Revision, Status, DateReceived, ReviewComments, Discipline, "
                + "SheetNumber, SectionNumber, Division, Contractor, ResponseDue) "
                + "VALUES(@docNumber, @projectNumber, @docType, @title, @revision, "
                + "@status, @dateReceived, @comments, @discipline, @sheet, "
                + "@section, @division, @contractor, @responseDue)";
            cmd.Parameters.AddWithValue("@docNumber", doc.DocNumber);
            cmd.Parameters.AddWithValue("@projectNumber", projectNumber);
            AddDocumentParameters(cmd, doc);
            cmd.ExecuteNonQuery();
        }
    }

    //UPDATE: saves everything that can change about a document
    public void UpdateDocument(Document doc)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText =
                "UPDATE Documents SET DocType = @docType, Title = @title, "
                + "Revision = @revision, Status = @status, "
                + "DateReceived = @dateReceived, ReviewComments = @comments, "
                + "Discipline = @discipline, SheetNumber = @sheet, "
                + "SectionNumber = @section, Division = @division, "
                + "Contractor = @contractor, ResponseDue = @responseDue "
                + "WHERE DocNumber = @docNumber";
            cmd.Parameters.AddWithValue("@docNumber", doc.DocNumber);
            AddDocumentParameters(cmd, doc);
            cmd.ExecuteNonQuery();
        }
    }

    //DELETE
    public void DeleteDocument(string docNumber)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM Documents WHERE DocNumber = @docNumber";
            cmd.Parameters.AddWithValue("@docNumber", docNumber);
            cmd.ExecuteNonQuery();
        }
    }

    //---------------------------------------------------------------
    // Contacts
    //---------------------------------------------------------------

    //CREATE: the contact's ID is saved as-is so the program and the
    //database always agree on it. Returns the ID.
    public int InsertContact(Contact contact, string projectNumber)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText =
                "INSERT INTO Contacts(ContactId, ProjectNumber, Name, Company, "
                + "Role, Email, ReceivesTypes) VALUES(@id, @projectNumber, @name, "
                + "@company, @role, @email, @receives)";
            cmd.Parameters.AddWithValue("@id", contact.ContactId);
            cmd.Parameters.AddWithValue("@projectNumber", projectNumber);
            AddContactParameters(cmd, contact);
            cmd.ExecuteNonQuery();
        }
        return contact.ContactId;
    }

    //UPDATE
    public void UpdateContact(Contact contact)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText =
                "UPDATE Contacts SET Name = @name, Company = @company, Role = @role, "
                + "Email = @email, ReceivesTypes = @receives WHERE ContactId = @id";
            cmd.Parameters.AddWithValue("@id", contact.ContactId);
            AddContactParameters(cmd, contact);
            cmd.ExecuteNonQuery();
        }
    }

    //DELETE
    public void DeleteContact(int contactId)
    {
        using (SQLiteConnection conn = Connect())
        using (SQLiteCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = "DELETE FROM Contacts WHERE ContactId = @id";
            cmd.Parameters.AddWithValue("@id", contactId);
            cmd.ExecuteNonQuery();
        }
    }

    //---------------------------------------------------------------
    // Private helpers
    //---------------------------------------------------------------

    //Fills in every Documents column except the key columns. Columns that
    //don't apply to a document's type are saved as NULL.
    private static void AddDocumentParameters(SQLiteCommand cmd, Document doc)
    {
        cmd.Parameters.AddWithValue("@docType", doc.DocType);
        cmd.Parameters.AddWithValue("@title", doc.Title);
        cmd.Parameters.AddWithValue("@revision", doc.Revision);
        cmd.Parameters.AddWithValue("@status", doc.Status);
        cmd.Parameters.AddWithValue("@dateReceived", DateText(doc.DateReceived));
        cmd.Parameters.AddWithValue("@comments", doc.ReviewComments);

        object discipline = DBNull.Value, sheet = DBNull.Value;
        object section = DBNull.Value, division = DBNull.Value;
        object contractor = DBNull.Value, responseDue = DBNull.Value;

        //Only the fields for this document's actual type are filled in
        if (doc is Drawing drawing)
        {
            discipline = drawing.Discipline;
            sheet = drawing.SheetNumber;
        }
        else if (doc is Specification spec)
        {
            section = spec.SectionNumber;
            division = spec.Division;
        }
        else if (doc is Submittal submittal)
        {
            contractor = submittal.Contractor;
            responseDue = DateText(submittal.ResponseDue);
        }

        cmd.Parameters.AddWithValue("@discipline", discipline);
        cmd.Parameters.AddWithValue("@sheet", sheet);
        cmd.Parameters.AddWithValue("@section", section);
        cmd.Parameters.AddWithValue("@division", division);
        cmd.Parameters.AddWithValue("@contractor", contractor);
        cmd.Parameters.AddWithValue("@responseDue", responseDue);
    }

    private static void AddContactParameters(SQLiteCommand cmd, Contact contact)
    {
        cmd.Parameters.AddWithValue("@name", contact.Name);
        cmd.Parameters.AddWithValue("@company", contact.Company);
        cmd.Parameters.AddWithValue("@role", contact.Role);
        cmd.Parameters.AddWithValue("@email", contact.Email);
        cmd.Parameters.AddWithValue("@receives", contact.ReceivesTypes);
    }

    //POLYMORPHISM: the DocType column decides which class is created, but
    //the method returns it as a Document. Columns are read in the order of
    //the SELECT in LoadProject.
    private static Document ReadDocument(SQLiteDataReader rdr)
    {
        string number = rdr.GetString(0);
        string type = rdr.GetString(1);
        string title = rdr.GetString(2);
        string revision = rdr.GetString(3);
        string status = rdr.GetString(4);
        DateTime received = ParseDate(rdr.GetString(5));
        string comments = ReadText(rdr, 6);

        switch (type)
        {
            case "Drawing":
                return new Drawing(number, title, revision, status, received,
                    ReadText(rdr, 7), ReadText(rdr, 8), comments);
            case "Specification":
                return new Specification(number, title, revision, status, received,
                    ReadText(rdr, 9), ReadText(rdr, 10), comments);
            case "Submittal":
                return new Submittal(number, title, revision, status, received,
                    ReadText(rdr, 11), ParseDate(rdr.GetString(12)), comments);
            default:
                throw new InvalidOperationException(
                    "Unknown document type in database: " + type);
        }
    }

    //Reads a text column that may be NULL, returning "" instead
    private static string ReadText(SQLiteDataReader rdr, int column)
    {
        return rdr.IsDBNull(column) ? "" : rdr.GetString(column);
    }

    private static string DateText(DateTime date)
    {
        return date.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);
    }

    private static DateTime ParseDate(string text)
    {
        return DateTime.ParseExact(text, DATE_FORMAT, CultureInfo.InvariantCulture);
    }
}
