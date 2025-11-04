Imports System.IO
Imports System.Linq

Public Class Form1


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim numText As String = txtNumber.Text.Trim()


        If Not IsNumeric(numText) Then
            MessageBox.Show("Please type a valid number.", "Invalid Input")
            txtNumber.Clear()
            txtNumber.Focus()
            Exit Sub
        End If


        Using writer As New StreamWriter("numbers.txt", True)
            writer.WriteLine(numText)
        End Using

        MessageBox.Show("Number saved!", "Success")
        txtNumber.Clear()
        txtNumber.Focus()
    End Sub


    Private Sub btnShowSorted_Click(sender As Object, e As EventArgs) Handles btnShowSorted.Click

        If Not File.Exists("numbers.txt") Then
            MessageBox.Show("No numbers found. Please add some first.")
            Exit Sub
        End If


        Dim numbers As New List(Of Integer)
        Using reader As New StreamReader("numbers.txt")
            While Not reader.EndOfStream
                Dim line As String = reader.ReadLine()
                Dim value As Integer
                If Integer.TryParse(line, value) Then
                    numbers.Add(value)
                End If
            End While
        End Using


        Dim sortedList = numbers.OrderBy(Function(n) n).ToList()


        lstNumbers.Items.Clear()
        For Each num In sortedList
            lstNumbers.Items.Add(num)
        Next
    End Sub

End Class
