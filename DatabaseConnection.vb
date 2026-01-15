Imports MySql.Data.MySqlClient

Public Class DatabaseConnection
    Private Shared connectionString As String = "server=localhost;user=root;password=;database=biblioteca_escolar;port=3306"
    Private Shared connection As MySqlConnection = Nothing

    Public Shared Function GetConnection() As MySqlConnection
        Try
            If connection Is Nothing OrElse connection.State = ConnectionState.Closed Then
                connection = New MySqlConnection(connectionString)
                connection.Open()
            End If
            Return connection
        Catch ex As Exception
            MessageBox.Show("Erro ao conectar ao banco de dados: " & ex.Message, "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Public Shared Sub CloseConnection()
        Try
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
                connection = Nothing
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao fechar conexão: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class