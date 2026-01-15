Imports MySql.Data.MySqlClient

Public Class FormEmprestimos
    Inherits Form

    ' Componentes da interface
    Private lblTitulo As Label
    Private lblLivro As Label
    Private cmbLivros As ComboBox
    Private lblUtilizador As Label
    Private cmbUtilizadores As ComboBox
    Private lblDataEmprestimo As Label
    Private dtpDataEmprestimo As DateTimePicker
    Private lblDataDevolucao As Label
    Private dtpDataDevolucao As DateTimePicker
    Private btnRegistarEmprestimo As Button
    Private btnRegistarDevolucao As Button
    Private btnLimpar As Button
    Private dgvEmprestimos As DataGridView
    Private lblMensagem As Label
    Private rbAtivos As RadioButton
    Private rbTodos As RadioButton
    Private currentEmprestimoId As Integer = -1

    Public Sub New()
        InitializeComponent()
        LoadComboBoxes()
        LoadEmprestimos()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Gestão de Empréstimos"
        Me.Size = New Size(950, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Título
        lblTitulo = New Label()
        lblTitulo.Text = "Gestão de Empréstimos"
        lblTitulo.Font = New Font("Arial", 16, FontStyle.Bold)
        lblTitulo.Location = New Point(20, 20)
        lblTitulo.Size = New Size(300, 30)
        Me.Controls.Add(lblTitulo)

        ' Livro
        lblLivro = New Label()
        lblLivro.Text = "Livro:"
        lblLivro.Location = New Point(20, 70)
        lblLivro.Size = New Size(80, 20)
        Me.Controls.Add(lblLivro)

        cmbLivros = New ComboBox()
        cmbLivros.Location = New Point(110, 70)
        cmbLivros.Size = New Size(300, 21)
        cmbLivros.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Controls.Add(cmbLivros)

        ' Utilizador
        lblUtilizador = New Label()
        lblUtilizador.Text = "Utilizador:"
        lblUtilizador.Location = New Point(20, 110)
        lblUtilizador.Size = New Size(80, 20)
        Me.Controls.Add(lblUtilizador)

        cmbUtilizadores = New ComboBox()
        cmbUtilizadores.Location = New Point(110, 110)
        cmbUtilizadores.Size = New Size(300, 21)
        cmbUtilizadores.DropDownStyle = ComboBoxStyle.DropDownList
        Me.Controls.Add(cmbUtilizadores)

        ' Data Empréstimo
        lblDataEmprestimo = New Label()
        lblDataEmprestimo.Text = "Data Empréstimo:"
        lblDataEmprestimo.Location = New Point(20, 150)
        lblDataEmprestimo.Size = New Size(100, 20)
        Me.Controls.Add(lblDataEmprestimo)

        dtpDataEmprestimo = New DateTimePicker()
        dtpDataEmprestimo.Location = New Point(130, 150)
        dtpDataEmprestimo.Size = New Size(120, 20)
        dtpDataEmprestimo.Format = DateTimePickerFormat.Short
        dtpDataEmprestimo.Value = DateTime.Now
        Me.Controls.Add(dtpDataEmprestimo)

        ' Data Devolução
        lblDataDevolucao = New Label()
        lblDataDevolucao.Text = "Data Devolução:"
        lblDataDevolucao.Location = New Point(270, 150)
        lblDataDevolucao.Size = New Size(100, 20)
        Me.Controls.Add(lblDataDevolucao)

        dtpDataDevolucao = New DateTimePicker()
        dtpDataDevolucao.Location = New Point(380, 150)
        dtpDataDevolucao.Size = New Size(120, 20)
        dtpDataDevolucao.Format = DateTimePickerFormat.Short
        dtpDataDevolucao.Value = DateTime.Now.AddDays(14) ' 2 semanas por padrão
        Me.Controls.Add(dtpDataDevolucao)

        ' Botões
        btnRegistarEmprestimo = New Button()
        btnRegistarEmprestimo.Text = "Registar Empréstimo"
        btnRegistarEmprestimo.Location = New Point(20, 190)
        btnRegistarEmprestimo.Size = New Size(150, 30)
        AddHandler btnRegistarEmprestimo.Click, AddressOf btnRegistarEmprestimo_Click
        Me.Controls.Add(btnRegistarEmprestimo)

        btnRegistarDevolucao = New Button()
        btnRegistarDevolucao.Text = "Registar Devolução"
        btnRegistarDevolucao.Location = New Point(180, 190)
        btnRegistarDevolucao.Size = New Size(150, 30)
        btnRegistarDevolucao.Enabled = False
        AddHandler btnRegistarDevolucao.Click, AddressOf btnRegistarDevolucao_Click
        Me.Controls.Add(btnRegistarDevolucao)

        btnLimpar = New Button()
        btnLimpar.Text = "Limpar"
        btnLimpar.Location = New Point(340, 190)
        btnLimpar.Size = New Size(100, 30)
        AddHandler btnLimpar.Click, AddressOf btnLimpar_Click
        Me.Controls.Add(btnLimpar)

        ' RadioButtons para filtro
        rbAtivos = New RadioButton()
        rbAtivos.Text = "Empréstimos Ativos"
        rbAtivos.Location = New Point(20, 230)
        rbAtivos.Size = New Size(150, 20)
        rbAtivos.Checked = True
        AddHandler rbAtivos.CheckedChanged, AddressOf rbFiltro_CheckedChanged
        Me.Controls.Add(rbAtivos)

        rbTodos = New RadioButton()
        rbTodos.Text = "Todos os Empréstimos"
        rbTodos.Location = New Point(180, 230)
        rbTodos.Size = New Size(150, 20)
        AddHandler rbTodos.CheckedChanged, AddressOf rbFiltro_CheckedChanged
        Me.Controls.Add(rbTodos)

        ' DataGridView
        dgvEmprestimos = New DataGridView()
        dgvEmprestimos.Location = New Point(20, 260)
        dgvEmprestimos.Size = New Size(870, 360)
        dgvEmprestimos.ReadOnly = True
        dgvEmprestimos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEmprestimos.AllowUserToAddRows = False
        dgvEmprestimos.MultiSelect = False
        dgvEmprestimos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddHandler dgvEmprestimos.SelectionChanged, AddressOf dgvEmprestimos_SelectionChanged
        Me.Controls.Add(dgvEmprestimos)

        ' Mensagem
        lblMensagem = New Label()
        lblMensagem.Location = New Point(20, 630)
        lblMensagem.Size = New Size(870, 30)
        lblMensagem.ForeColor = Color.Red
        Me.Controls.Add(lblMensagem)
    End Sub

    Private Sub LoadComboBoxes()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    ' Carregar Livros Disponíveis
                    cmbLivros.Items.Clear()
                    Dim queryLivros As String = "SELECT id, titulo, autor FROM livros WHERE estado = 'Disponível' ORDER BY titulo"
                    Using cmd As New MySqlCommand(queryLivros, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                cmbLivros.Items.Add(New KeyValuePair(Of Integer, String)(reader.GetInt32("id"), 
                                    reader.GetString("titulo") & " (" & reader.GetString("autor") & ")"))
                            End While
                        End Using
                    End Using

                    ' Carregar Utilizadores
                    cmbUtilizadores.Items.Clear()
                    Dim queryUtilizadores As String = "SELECT id, nome, turma FROM utilizadores ORDER BY nome"
                    Using cmd As New MySqlCommand(queryUtilizadores, conn)
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                cmbUtilizadores.Items.Add(New KeyValuePair(Of Integer, String)(reader.GetInt32("id"), 
                                    reader.GetString("nome") & " (" & reader.GetString("turma") & ")"))
                            End While
                        End Using
                    End Using

                    ' Configurar DisplayMember para os ComboBox
                    cmbLivros.DisplayMember = "Value"
                    cmbUtilizadores.DisplayMember = "Value"
                End If
            End Using
        Catch ex As Exception
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "Erro ao carregar dados: " & ex.Message
        End Try
    End Sub

    Private Sub LoadEmprestimos()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String
                    If rbAtivos.Checked Then
                        query = "SELECT e.id, l.titulo, u.nome, u.turma, e.data_emprestimo, e.data_devolucao, e.status " &
                                "FROM emprestimos e " &
                                "INNER JOIN livros l ON e.livro_id = l.id " &
                                "INNER JOIN utilizadores u ON e.utilizador_id = u.id " &
                                "WHERE e.status = 'Ativo' " &
                                "ORDER BY e.data_emprestimo DESC"
                    Else
                        query = "SELECT e.id, l.titulo, u.nome, u.turma, e.data_emprestimo, e.data_devolucao, e.status " &
                                "FROM emprestimos e " &
                                "INNER JOIN livros l ON e.livro_id = l.id " &
                                "INNER JOIN utilizadores u ON e.utilizador_id = u.id " &
                                "ORDER BY e.data_emprestimo DESC"
                    End If

                    Dim adapter As New MySqlDataAdapter(query, conn)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    dgvEmprestimos.DataSource = table

                    ' Configurar cabeçalhos das colunas
                    If dgvEmprestimos.Columns.Count > 0 Then
                        dgvEmprestimos.Columns(0).HeaderText = "ID Empréstimo"
                        dgvEmprestimos.Columns(1).HeaderText = "Livro"
                        dgvEmprestimos.Columns(2).HeaderText = "Utilizador"
                        dgvEmprestimos.Columns(3).HeaderText = "Turma"
                        dgvEmprestimos.Columns(4).HeaderText = "Data Empréstimo"
                        dgvEmprestimos.Columns(5).HeaderText = "Data Devolução"
                        dgvEmprestimos.Columns(6).HeaderText = "Status"
                    End If
                End If
            End Using
        Catch ex As Exception
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "Erro ao carregar empréstimos: " & ex.Message
        End Try
    End Sub

    Private Sub btnRegistarEmprestimo_Click(sender As Object, e As EventArgs)
        If ValidarCampos() Then
            Try
                Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                    If conn IsNot Nothing Then
                        ' Verificar se o livro está disponível
                        Dim livroId As Integer = CType(cmbLivros.SelectedItem, KeyValuePair(Of Integer, String)).Key
                        Dim checkQuery As String = "SELECT estado FROM livros WHERE id = @id"
                        Using checkCmd As New MySqlCommand(checkQuery, conn)
                            checkCmd.Parameters.AddWithValue("@id", livroId)
                            Dim estado As String = checkCmd.ExecuteScalar().ToString()
                            If estado <> "Disponível" Then
                                lblMensagem.ForeColor = Color.Red
                                lblMensagem.Text = "O livro selecionado não está disponível!"
                                Return
                            End If
                        End Using

                        ' Inserir empréstimo
                        Dim query As String = "INSERT INTO emprestimos (livro_id, utilizador_id, data_emprestimo, data_devolucao) " &
                                            "VALUES (@livro_id, @utilizador_id, @data_emprestimo, @data_devolucao)"
                        
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@livro_id", livroId)
                            cmd.Parameters.AddWithValue("@utilizador_id", CType(cmbUtilizadores.SelectedItem, KeyValuePair(Of Integer, String)).Key)
                            cmd.Parameters.AddWithValue("@data_emprestimo", dtpDataEmprestimo.Value.ToString("yyyy-MM-dd"))
                            cmd.Parameters.AddWithValue("@data_devolucao", dtpDataDevolucao.Value.ToString("yyyy-MM-dd"))

                            If cmd.ExecuteNonQuery() > 0 Then
                                ' Atualizar estado do livro
                                Dim updateQuery As String = "UPDATE livros SET estado = 'Emprestado' WHERE id = @id"
                                Using updateCmd As New MySqlCommand(updateQuery, conn)
                                    updateCmd.Parameters.AddWithValue("@id", livroId)
                                    updateCmd.ExecuteNonQuery()
                                End Using

                                lblMensagem.ForeColor = Color.Green
                                lblMensagem.Text = "Empréstimo registado com sucesso!"
                                LimparCampos()
                                LoadComboBoxes()
                                LoadEmprestimos()
                            End If
                        End Using
                    End If
                End Using
            Catch ex As Exception
                lblMensagem.ForeColor = Color.Red
                lblMensagem.Text = "Erro ao registar empréstimo: " & ex.Message
            End Try
        End If
    End Sub

    Private Sub btnRegistarDevolucao_Click(sender As Object, e As EventArgs)
        If currentEmprestimoId > 0 Then
            If MessageBox.Show("Tem certeza que deseja registar a devolução deste livro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                        If conn IsNot Nothing Then
                            ' Obter dados do empréstimo
                            Dim emprestimoQuery As String = "SELECT livro_id FROM emprestimos WHERE id = @id"
                            Dim livroId As Integer
                            Using emprestimoCmd As New MySqlCommand(emprestimoQuery, conn)
                                emprestimoCmd.Parameters.AddWithValue("@id", currentEmprestimoId)
                                livroId = CInt(emprestimoCmd.ExecuteScalar())
                            End Using

                            ' Atualizar empréstimo
                            Dim query As String = "UPDATE emprestimos SET status = 'Devolvido', data_devolucao = @data_devolucao WHERE id = @id"
                            Using cmd As New MySqlCommand(query, conn)
                                cmd.Parameters.AddWithValue("@id", currentEmprestimoId)
                                cmd.Parameters.AddWithValue("@data_devolucao", DateTime.Now.ToString("yyyy-MM-dd"))

                                If cmd.ExecuteNonQuery() > 0 Then
                                    ' Atualizar estado do livro
                                    Dim updateQuery As String = "UPDATE livros SET estado = 'Disponível' WHERE id = @id"
                                    Using updateCmd As New MySqlCommand(updateQuery, conn)
                                        updateCmd.Parameters.AddWithValue("@id", livroId)
                                        updateCmd.ExecuteNonQuery()
                                    End Using

                                    lblMensagem.ForeColor = Color.Green
                                    lblMensagem.Text = "Devolução registada com sucesso!"
                                    LimparCampos()
                                    LoadComboBoxes()
                                    LoadEmprestimos()
                                    currentEmprestimoId = -1
                                    btnRegistarDevolucao.Enabled = False
                                End If
                            End Using
                        End If
                    End Using
                Catch ex As Exception
                    lblMensagem.ForeColor = Color.Red
                    lblMensagem.Text = "Erro ao registar devolução: " & ex.Message
                End Try
            End If
        End If
    End Sub

    Private Sub btnLimpar_Click(sender As Object, e As EventArgs)
        LimparCampos()
    End Sub

    Private Sub rbFiltro_CheckedChanged(sender As Object, e As EventArgs)
        LoadEmprestimos()
    End Sub

    Private Sub dgvEmprestimos_SelectionChanged(sender As Object, e As EventArgs)
        If dgvEmprestimos.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvEmprestimos.SelectedRows(0)
            currentEmprestimoId = CInt(row.Cells(0).Value)
            Dim status As String = row.Cells(6).Value.ToString()

            btnRegistarDevolucao.Enabled = (status = "Ativo")
        End If
    End Sub

    Private Sub LimparCampos()
        cmbLivros.SelectedIndex = -1
        cmbUtilizadores.SelectedIndex = -1
        dtpDataEmprestimo.Value = DateTime.Now
        dtpDataDevolucao.Value = DateTime.Now.AddDays(14)
        lblMensagem.Text = String.Empty
        currentEmprestimoId = -1
        btnRegistarDevolucao.Enabled = False
        dgvEmprestimos.ClearSelection()
    End Sub

    Private Function ValidarCampos() As Boolean
        If cmbLivros.SelectedIndex = -1 Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "Selecione um livro!"
            cmbLivros.Focus()
            Return False
        End If

        If cmbUtilizadores.SelectedIndex = -1 Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "Selecione um utilizador!"
            cmbUtilizadores.Focus()
            Return False
        End If

        If dtpDataDevolucao.Value <= dtpDataEmprestimo.Value Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "A data de devolução deve ser posterior à data de empréstimo!"
            dtpDataDevolucao.Focus()
            Return False
        End If

        Return True
    End Function
End Class