Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Data.SqlClient
Imports HospitalPatientRecords
Imports HospitalPatientRecords.My

Public Class Form1
    Dim conn As MySqlConnection

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        conn.ConneionString = "server=localhost; userid=root; password=root; database=hospitalrecord_db"
    End Sub
End Class
