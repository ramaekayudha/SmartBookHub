Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers
Imports SmartBookHub.Models
Imports SmartBookHub.Services

    ''' <summary>
    ''' Dialog tambah/ubah pelanggan. Validasi dan penyimpanan dilakukan service;
    ''' dialog hanya menampilkan pesan kesalahan dan tidak mencatat data pribadi.
    ''' </summary>
    Public Class FrmCustomerEdit

        Private ReadOnly _service As New CustomerService()
        Private _customerId As Integer

        Public Sub New()
            Me.New(Nothing)
        End Sub

        Public Sub New(customer As CustomerModel)
            InitializeComponent()
            UiTheme.StylePrimaryButton(Me.btnSave)
            UiTheme.StyleSecondaryButton(Me.btnCancel)

            If customer Is Nothing Then
                Return
            End If

            _customerId = customer.CustomerID
            Me.lblTitle.Text = "Ubah Pelanggan"
            Me.txtName.Text = If(customer.CustomerName, String.Empty)
            Me.txtPhone.Text = If(customer.Phone, String.Empty)
            Me.txtEmail.Text = If(customer.Email, String.Empty)
            Me.txtAddress.Text = If(customer.Address, String.Empty)
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            Me.lblError.Text = String.Empty

            Dim customer As New CustomerModel()
            customer.CustomerID = _customerId
            customer.CustomerName = Me.txtName.Text
            customer.Phone = Me.txtPhone.Text
            customer.Email = Me.txtEmail.Text
            customer.Address = Me.txtAddress.Text

            Try
                If _customerId > 0 Then
                    _service.Update(customer)
                Else
                    _service.Create(customer)
                End If

                Me.DialogResult = DialogResult.OK
                Me.Close()
            Catch ex As ArgumentException
                Me.lblError.Text = ex.Message
            Catch ex As InvalidOperationException
                Me.lblError.Text = ex.Message
            Catch ex As UnauthorizedAccessException
                Me.lblError.Text = "Anda tidak memiliki akses untuk menyimpan data pelanggan."
            Catch ex As Exception
                MessageBox.Show(Me, "Data pelanggan gagal disimpan. Periksa koneksi database lalu coba lagi.",
                                "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Sub txtField_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged, txtPhone.TextChanged, txtEmail.TextChanged
            If Me.lblError.Text.Length > 0 Then
                Me.lblError.Text = String.Empty
            End If
        End Sub

    End Class
