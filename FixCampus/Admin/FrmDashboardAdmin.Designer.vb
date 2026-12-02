Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

' Tampilan diwarisi dari FrmDashboardDasar (Umum\FrmDashboardDasar.vb).
' Menu sidebar ditambahkan lewat kode di FrmDashboardAdmin.vb.
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDashboardAdmin
    Inherits FrmDashboardDasar

    Private components As IContainer

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then components.Dispose()
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        SuspendLayout()
        '
        ' FrmDashboardAdmin
        '
        Name = "FrmDashboardAdmin"
        Text = "Dashboard Admin - FixCampus"
        ResumeLayout(False)
        PerformLayout()
    End Sub
End Class
