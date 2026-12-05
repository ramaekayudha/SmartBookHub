Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports SmartBookHub.Helpers

Partial Public Class CtlDashboard
    Inherits UserControl

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents flpCards As FlowLayoutPanel
    Friend WithEvents lblInfo As Label

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New Panel()
        Me.lblHeading = New Label()
        Me.btnRefresh = New Button()
        Me.flpCards = New FlowLayoutPanel()
        Me.lblInfo = New Label()
        Me.pnlHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        ' pnlHeader
        '
        Me.pnlHeader.BackColor = UiTheme.AppBackground
        Me.pnlHeader.Dock = DockStyle.Top
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New Size(900, 48)
        Me.pnlHeader.Controls.Add(Me.lblHeading)
        Me.pnlHeader.Controls.Add(Me.btnRefresh)
        '
        ' lblHeading
        '
        Me.lblHeading.Dock = DockStyle.Left
        Me.lblHeading.Font = UiTheme.FontH2
        Me.lblHeading.ForeColor = UiTheme.PrimaryText
        Me.lblHeading.TextAlign = ContentAlignment.MiddleLeft
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New Size(320, 48)
        Me.lblHeading.Text = "Ringkasan Bisnis"
        '
        ' btnRefresh
        '
        Me.btnRefresh.Dock = DockStyle.Right
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New Size(130, 40)
        Me.btnRefresh.Text = "Muat Ulang"
        '
        ' flpCards
        '
        Me.flpCards.BackColor = UiTheme.AppBackground
        Me.flpCards.Dock = DockStyle.Top
        Me.flpCards.FlowDirection = FlowDirection.LeftToRight
        Me.flpCards.Name = "flpCards"
        Me.flpCards.Padding = New Padding(0, 8, 0, 0)
        Me.flpCards.Size = New Size(900, 264)
        Me.flpCards.WrapContents = True
        '
        ' lblInfo
        '
        Me.lblInfo.BackColor = UiTheme.AppBackground
        Me.lblInfo.Dock = DockStyle.Fill
        Me.lblInfo.Font = UiTheme.FontBody
        Me.lblInfo.ForeColor = UiTheme.SecondaryText
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Padding = New Padding(0, 10, 0, 0)
        Me.lblInfo.Text = ""
        '
        ' CtlDashboard
        '
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.BackColor = UiTheme.AppBackground
        Me.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.flpCards)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "CtlDashboard"
        Me.Size = New Size(900, 480)
        Me.pnlHeader.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub
End Class
