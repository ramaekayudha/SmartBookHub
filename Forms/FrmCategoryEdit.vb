Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services

    ''' <summary>Dialog tambah/ubah kategori. Validasi dan penyimpanan lewat service.</summary>
    Public Class FrmCategoryEdit

        Private ReadOnly _service As New CategoryService()
        Private _categoryId As Integer

        Public Sub New()
            Me.New(Nothing)
        End Sub

        Public Sub New(category As CategoryModel)
            InitializeComponent()
            UiTheme.StylePrimaryButton(Me.btnSave)
            UiTheme.StyleSecondaryButton(Me.btnCancel)

            If category IsNot Nothing Then
                _categoryId = category.CategoryID
                Me.lblTitle.Text = "Ubah Kategori"
                Me.txtName.Text = category.CategoryName
            End If
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            Me.lblError.Text = String.Empty

            Try
                If _categoryId > 0 Then
                    _service.Update(_categoryId, Me.txtName.Text)
                Else
                    _service.Create(Me.txtName.Text)
                End If

                Me.DialogResult = DialogResult.OK
                Me.Close()
            Catch ex As ArgumentException
                Me.lblError.Text = ex.Message
                Me.txtName.Focus()
            Catch ex As InvalidOperationException
                Me.lblError.Text = ex.Message
            Catch ex As UnauthorizedAccessException
                Me.lblError.Text = "Anda tidak memiliki akses untuk menyimpan kategori."
            Catch ex As Exception
                MessageBox.Show(Me, "Kategori gagal disimpan. Periksa koneksi database lalu coba lagi.",
                                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged
            If Me.lblError.Text.Length > 0 Then
                Me.lblError.Text = String.Empty
            End If
        End Sub

    End Class