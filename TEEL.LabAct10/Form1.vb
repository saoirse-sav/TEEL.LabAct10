Imports System.IO

Public Class Form1

    Dim filePath As String = "Sample.txt"
    Private Sub btnWrite_Click(sender As Object, e As EventArgs) Handles btnWrite.Click
        Try
            Dim filePath As String = "sample.txt"
            Dim Number As Integer
            Number = NumericUpDown1.Value

            Using writer As New StreamWriter(filePath, True) 'True to append
                writer.WriteLine(Number)

            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try


        MessageBox.Show("Data written successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
        Dim filePath As String = "sample.txt"

        Using Reader As New StreamReader(filePath)
            Dim content As String = Reader.ReadToEnd()
            MessageBox.Show(content, "File Content: ")
        End Using

        Using reader As New StreamReader(filePath)
            Dim line As String = reader.ReadLine()
            While (line IsNot Nothing)
                ListBox1.Items.Add(line)
                line = reader.ReadLine()
            End While
        End Using

    End Sub
End Class
