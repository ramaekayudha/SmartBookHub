Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Data

    ''' <summary>
    ''' Konfigurasi aplikasi. Tidak menyimpan kredensial: memakai Integrated Security
    ''' ke instance SQL Server LocalDB. Sesuaikan LocalDbInstance bila mesin memakai nama lain.
    ''' </summary>
    Public NotInheritable Class AppConfig

        Private Sub New()
        End Sub

        Public Const ApplicationName As String = "SMARTBOOK HUB"
        Public Const DatabaseName As String = "SmartBookHub"
        Public Const LocalDbInstance As String = "(LocalDB)\MSSQLLocalDB"

        ' Konstanten bisnis sesuai SRS (Bab XI).
        Public Const TAX_RATE As Decimal = 0.11D
        Public Const MAX_FILE_SIZE As Integer = 10000000

        Public Shared ReadOnly Property ApplicationConnectionString As String
            Get
                Return "Data Source=" & LocalDbInstance & ";Initial Catalog=" & DatabaseName & _
                       ";Integrated Security=True;MultipleActiveResultSets=True;Connect Timeout=15"
            End Get
        End Property

        Public Shared ReadOnly Property MasterConnectionString As String
            Get
                Return "Data Source=" & LocalDbInstance & ";Initial Catalog=master;Integrated Security=True;Connect Timeout=15"
            End Get
        End Property

    End Class

End Namespace
