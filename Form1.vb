Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If Not String.IsNullOrEmpty(TextBox1.Text) Then
                If TextBox1.Text = "nazifa@accenture.com" Then
                    If Not String.IsNullOrEmpty(TextBox2.Text) Then
                        If TextBox2.Text = "Password@123" Then
                            MessageBox.Show("Credentials validated successfully.")
                        Else
                            MessageBox.Show("Incorrect password!")
                        End If
                    Else
                        MessageBox.Show("Please enter password!")
                    End If
                Else
                    MessageBox.Show("Incorrect username!")
                End If
            Else
                MessageBox.Show("Please enter username!")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
End Class
