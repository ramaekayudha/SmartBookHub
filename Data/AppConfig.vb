Option Strict On
Option Explicit On
Option Infer On

Imports System

Namespace Data

    ''' <summary>
    ''' Konfigurasi aplikasi. Tidak menyimpan kredensial: memakai Integrated Security
    ''' ke instance SQL Server LocalDB. Nama database dapat diarahkan lewat environment
    ''' variable SMARTBOOKHUB_DBNAME (dipakai untuk pengujian dengan database verifikasi).
    ''' </summary>
    Public NotInheritable Class AppConfig

        Private Sub New()
        End Sub

        Public Const ApplicationName As String = "SMARTBOOK HUB"
        Public Const DefaultDatabaseName As String = "SmartBookHub"
        Public Const DatabaseNameEnvironmentVariable As String = "SMARTBOOKHUB_DBNAME"
        Public Const LocalDbInstance As String = "(LocalDB)\MSSQLLocalDB"

        ' Konstanten bisnis sesuai SRS (Bab XI).
        Public Const TAX_RATE As Decimal = 0.11D
        Public Const MAX_FILE_SIZE As Integer = 10000000

        ''' <summary>
        ''' Nama database aktif. Default SmartBookHub; dapat dioverride untuk
        ''' pengujian memakai database verifikasi terpisah.
        ''' </summary>
        Public Shared ReadOnly Property DatabaseName As String
            Get
                Dim configured As String = Environment.GetEnvironmentVariable(DatabaseNameEnvironmentVariable)
                If String.IsNullOrEmpty(configured) Then
                    Return DefaultDatabaseName
                End If
                If Not DatabaseNamePolicy.IsValid(configured) Then
                    Throw New InvalidOperationException(
                        "Nama database override (SMARTBOOKHUB_DBNAME) tidak valid. " &
                        "Gunakan huruf, angka, atau garis bawah, maksimal 60 karakter.")
                End If
                Return configured
            End Get
        End Property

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
