Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient

Namespace Data

    ''' <summary>
    ''' Membuat database dan tabel yang belum ada. Semua objek dijaga dengan
    ''' IF NOT EXISTS / IF OBJECT_ID sehingga aman dijalankan berulang dan
    ''' TIDAK menghapus atau menimpa data lama.
    ''' </summary>
    Public NotInheritable Class DatabaseInitializer

        Private Sub New()
        End Sub

        Public Shared Sub EnsureDatabase()
            Using connection As SqlConnection = Database.OpenMasterConnection()
                Dim databaseName As String = AppConfig.DatabaseName
                Using command As New SqlCommand()
                    command.Connection = connection
                    command.CommandText = _
                        "IF DB_ID(@DatabaseName) IS NULL " & _
                        "BEGIN " & _
                        "    CREATE DATABASE [" & databaseName & "]; " & _
                        "END"
                    command.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128).Value = databaseName
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        Public Shared Sub EnsureSchema()
            Using connection As SqlConnection = Database.OpenConnection()
                For Each statement As String In SchemaStatements()
                    Using command As New SqlCommand(statement, connection)
                        command.ExecuteNonQuery()
                    End Using
                Next
            End Using
        End Sub

        Private Shared Function SchemaStatements() As String()
            Dim statements As New List(Of String)

            statements.Add(
                "IF OBJECT_ID(N'dbo.Users', N'U') IS NULL " &
                "CREATE TABLE dbo.Users (" &
                "    UserID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY, " &
                "    Username NVARCHAR(50) NOT NULL, " &
                "    Password NVARCHAR(400) NOT NULL, " &
                "    Role NVARCHAR(20) NOT NULL" &
                ");")

            statements.Add(
                "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Users_Username' AND object_id = OBJECT_ID(N'dbo.Users')) " &
                "CREATE UNIQUE INDEX UX_Users_Username ON dbo.Users (Username);")

            statements.Add(
                "IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL " &
                "CREATE TABLE dbo.Categories (" &
                "    CategoryID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY, " &
                "    CategoryName NVARCHAR(100) NOT NULL" &
                ");")

            statements.Add(
                "IF OBJECT_ID(N'dbo.Books', N'U') IS NULL " &
                "CREATE TABLE dbo.Books (" &
                "    BookID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY, " &
                "    BookCode NVARCHAR(30) NOT NULL, " &
                "    Title NVARCHAR(200) NOT NULL, " &
                "    Author NVARCHAR(150) NULL, " &
                "    ISBN NVARCHAR(30) NULL, " &
                "    CategoryID INT NULL, " &
                "    Price DECIMAL(18,2) NOT NULL CONSTRAINT DF_Books_Price DEFAULT (0), " &
                "    Stock INT NOT NULL CONSTRAINT DF_Books_Stock DEFAULT (0), " &
                "    CoverPath NVARCHAR(260) NULL, " &
                "    ProductType NVARCHAR(20) NOT NULL CONSTRAINT DF_Books_ProductType DEFAULT (N'Buku'), " &
                "    CONSTRAINT CK_Books_Stock CHECK (Stock >= 0), " &
                "    CONSTRAINT FK_Books_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories (CategoryID)" &
                ");")

            statements.Add(
                "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Books_BookCode' AND object_id = OBJECT_ID(N'dbo.Books')) " &
                "CREATE UNIQUE INDEX UX_Books_BookCode ON dbo.Books (BookCode);")

            statements.Add(
                "IF OBJECT_ID(N'dbo.Ebooks', N'U') IS NULL " &
                "CREATE TABLE dbo.Ebooks (" &
                "    EbookID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Ebooks PRIMARY KEY, " &
                "    EbookCode NVARCHAR(30) NOT NULL, " &
                "    Title NVARCHAR(200) NOT NULL, " &
                "    Author NVARCHAR(150) NULL, " &
                "    CategoryID INT NULL, " &
                "    Price DECIMAL(18,2) NOT NULL CONSTRAINT DF_Ebooks_Price DEFAULT (0), " &
                "    CoverPath NVARCHAR(260) NULL, " &
                "    PdfPath NVARCHAR(260) NULL, " &
                "    CONSTRAINT FK_Ebooks_Categories FOREIGN KEY (CategoryID) REFERENCES dbo.Categories (CategoryID)" &
                ");")

            statements.Add(
                "IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Ebooks_EbookCode' AND object_id = OBJECT_ID(N'dbo.Ebooks')) " &
                "CREATE UNIQUE INDEX UX_Ebooks_EbookCode ON dbo.Ebooks (EbookCode);")

            statements.Add(
                "IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL " &
                "CREATE TABLE dbo.Customers (" &
                "    CustomerID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY, " &
                "    CustomerName NVARCHAR(150) NOT NULL, " &
                "    Phone NVARCHAR(30) NULL, " &
                "    Email NVARCHAR(150) NULL, " &
                "    Address NVARCHAR(300) NULL" &
                ");")

            statements.Add(
                "IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL " &
                "CREATE TABLE dbo.Transactions (" &
                "    TransactionID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Transactions PRIMARY KEY, " &
                "    TransactionDate DATETIME2 NOT NULL CONSTRAINT DF_Transactions_Date DEFAULT (SYSDATETIME()), " &
                "    CustomerID INT NULL, " &
                "    PaymentMethod NVARCHAR(20) NOT NULL, " &
                "    TotalAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_Transactions_Total DEFAULT (0), " &
                "    CONSTRAINT FK_Transactions_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers (CustomerID)" &
                ");")

            statements.Add(
                "IF OBJECT_ID(N'dbo.TransactionDetails', N'U') IS NULL " &
                "CREATE TABLE dbo.TransactionDetails (" &
                "    DetailID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TransactionDetails PRIMARY KEY, " &
                "    TransactionID INT NOT NULL, " &
                "    ProductType NVARCHAR(20) NOT NULL, " &
                "    ProductID INT NOT NULL, " &
                "    Quantity INT NOT NULL, " &
                "    Price DECIMAL(18,2) NOT NULL, " &
                "    Subtotal DECIMAL(18,2) NOT NULL, " &
                "    CONSTRAINT CK_TransactionDetails_Quantity CHECK (Quantity > 0), " &
                "    CONSTRAINT FK_TransactionDetails_Transactions FOREIGN KEY (TransactionID) " &
                "        REFERENCES dbo.Transactions (TransactionID) ON DELETE CASCADE" &
                ");")

            Return statements.ToArray()

        End Function

    End Class

End Namespace
