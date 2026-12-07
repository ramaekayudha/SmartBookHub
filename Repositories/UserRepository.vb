Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports SmartBookHub.Data
Imports SmartBookHub.Enums
Imports SmartBookHub.Models

Namespace Repositories

    ''' <summary>Akses data tabel dbo.Users dengan query berparameter.</summary>
    Public Class UserRepository

        Public Function CountUsers() As Integer
            Return Database.ExecuteScalarAsInt("SELECT COUNT(1) FROM dbo.Users")
        End Function

        Public Function GetByUsername(username As String) As UserModel
            Const sql As String = "SELECT UserID, Username, Password, Role FROM dbo.Users WHERE Username = @Username"
            Dim pUsername As New SqlParameter("@Username", SqlDbType.NVarChar, 50)
            pUsername.Value = username

            Dim table As DataTable = Database.ExecuteDataTable(sql, pUsername)
            If table.Rows.Count = 0 Then
                Return Nothing
            End If

            Dim row As DataRow = table.Rows(0)
            Dim user As New UserModel()
            user.UserID = Convert.ToInt32(row("UserID"))
            user.Username = Convert.ToString(row("Username"))
            user.PasswordHash = Convert.ToString(row("Password"))
            user.Role = EnumMap.RoleFromDb(Convert.ToString(row("Role")))
            Return user
        End Function

        Public Function GetUsers() As List(Of UserSummaryModel)
            Const sql As String =
                "SELECT UserID, Username, Role FROM dbo.Users ORDER BY UserID"
            Dim table As DataTable = Database.ExecuteDataTable(sql)
            Dim users As New List(Of UserSummaryModel)()

            For Each row As DataRow In table.Rows
                Dim user As New UserSummaryModel()
                user.UserID = Convert.ToInt32(row("UserID"))
                user.Username = Convert.ToString(row("Username"))
                user.Role = EnumMap.RoleFromDb(Convert.ToString(row("Role")))
                users.Add(user)
            Next

            Return users
        End Function

        Public Function GetSummaryById(userId As Integer) As UserSummaryModel
            Const sql As String =
                "SELECT UserID, Username, Role FROM dbo.Users WHERE UserID = @UserID"
            Dim pUserId As New SqlParameter("@UserID", SqlDbType.Int)
            pUserId.Value = userId

            Dim table As DataTable = Database.ExecuteDataTable(sql, pUserId)
            If table.Rows.Count = 0 Then
                Return Nothing
            End If

            Dim row As DataRow = table.Rows(0)
            Dim user As New UserSummaryModel()
            user.UserID = Convert.ToInt32(row("UserID"))
            user.Username = Convert.ToString(row("Username"))
            user.Role = EnumMap.RoleFromDb(Convert.ToString(row("Role")))
            Return user
        End Function

        ''' <summary>
        ''' Insert pengguna generik. Alur produksi tidak memakainya (Operator memakai
        ''' CreateOperator dan Administrator Awal memakai CreateInitialAdministratorIfNone),
        ''' tetapi dipertahankan sebagai primitif repository bagi harness regresi milestone
        ''' dan seeder demo yang membuat akun dengan role tertentu.
        ''' </summary>
        Public Function CreateUser(username As String, passwordHash As String, role As UserRole) As Integer
            Const sql As String =
                "INSERT INTO dbo.Users (Username, Password, Role) VALUES (@Username, @Password, @Role); " &
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"
            Dim pUsername As New SqlParameter("@Username", SqlDbType.NVarChar, 50)
            pUsername.Value = username
            Dim pPassword As New SqlParameter("@Password", SqlDbType.NVarChar, 400)
            pPassword.Value = passwordHash
            Dim pRole As New SqlParameter("@Role", SqlDbType.NVarChar, 20)
            pRole.Value = EnumMap.RoleToDb(role)
            Return Database.ExecuteScalarAsInt(sql, pUsername, pPassword, pRole)
        End Function

        Public Function CreateOperator(username As String, passwordHash As String) As Integer
            Const sql As String = _
                "INSERT INTO dbo.Users (Username, Password, Role) VALUES (@Username, @Password, N'Operator'); " & _
                "SELECT CAST(SCOPE_IDENTITY() AS INT);"

            Dim pUsername As New SqlParameter("@Username", SqlDbType.NVarChar, 50)
            pUsername.Value = username
            Dim pPassword As New SqlParameter("@Password", SqlDbType.NVarChar, 400)
            pPassword.Value = passwordHash
            Return Database.ExecuteScalarAsInt(sql, pUsername, pPassword)
        End Function

        Public Function ResetOperatorPassword(userId As Integer, passwordHash As String) As Boolean
            Const sql As String =
                "UPDATE dbo.Users SET Password = @Password " &
                "WHERE UserID = @UserID AND Role = N'Operator'"
            Dim pPassword As New SqlParameter("@Password", SqlDbType.NVarChar, 400)
            pPassword.Value = passwordHash
            Dim pUserId As New SqlParameter("@UserID", SqlDbType.Int)
            pUserId.Value = userId
            Return Database.ExecuteNonQuery(sql, pPassword, pUserId) = 1
        End Function

        ''' <summary>
        ''' Membuat user pertama secara atomik: mengunci tabel Users dalam transaksi,
        ''' memvalidasi ulang jumlah user, lalu insert. Mengembalikan -1 bila sudah
        ''' ada user. Unique index Username tetap menjadi pengaman terakhir.
        ''' </summary>
        Public Function CreateInitialAdministratorIfNone(username As String, passwordHash As String) As Integer
            Using connection As SqlConnection = Database.OpenConnection()
                Using transaction As SqlTransaction = connection.BeginTransaction(IsolationLevel.Serializable)
                    Dim existingUsers As Integer
                    Using checkCommand As New SqlCommand("SELECT COUNT(1) FROM dbo.Users WITH (TABLOCKX, HOLDLOCK)", connection, transaction)
                        existingUsers = Convert.ToInt32(checkCommand.ExecuteScalar())
                    End Using

                    If existingUsers > 0 Then
                        transaction.Rollback()
                        Return -1
                    End If

                    Const insertSql As String = _
                        "INSERT INTO dbo.Users (Username, Password, Role) VALUES (@Username, @Password, N'Administrator'); " & _
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);"

                    Dim newId As Integer
                    Using insertCommand As New SqlCommand(insertSql, connection, transaction)
                        insertCommand.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                        insertCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 400).Value = passwordHash
                        newId = Convert.ToInt32(insertCommand.ExecuteScalar())
                    End Using

                    transaction.Commit()
                    Return newId
                End Using
            End Using
        End Function

    End Class

End Namespace
