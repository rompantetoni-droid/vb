Imports MySql.Data.MySqlClient

Public Class FormLivros
    Inherits Form

    ' Componentes da interface
    Private lblTitulo As Label
    Private lblTituloLivro As Label
    Private txtTitulo As TextBox
    Private lblAutor As Label
    Private txtAutor As TextBox
    Private lblAno As Label
    Private txtAno As TextBox
    Private lblEstado As Label
    Private cmbEstado As ComboBox
    Private btnAdicionar As Button
    Private btnEditar As Button
    Private btnEliminar As Button
    Private btnLimpar As Button
    Private btnPesquisar As Button
    Private txtPesquisa As TextBox
    Private dgvLivros As DataGridView
    Private lblMensagem As Label
    Private currentId As Integer = -1

    Public Sub New()
        InitializeComponent()
        LoadLivros()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Gestão de Livros"
        Me.Size = New Size(900, 650)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Título
        lblTitulo = New Label()
        lblTitulo.Text = "Gestão de Livros"
        lblTitulo.Font = New Font("Arial", 16, FontStyle.Bold)
        lblTitulo.Location = New Point(20, 20)
        lblTitulo.Size = New Size(300, 30)
        Me.Controls.Add(lblTitulo)

        ' Campo de pesquisa
        txtPesquisa = New TextBox()
        txtPesquisa.Location = New Point(20, 70)
        txtPesquisa.Size = New Size(250, 20)
        txtPesquisa.PlaceholderText = "Pesquisar por título ou autor..."
        Me.Controls.Add(txtPesquisa)

        btnPesquisar = New Button()
        btnPesquisar.Text = "Pesquisar"
        btnPesquisar.Location = New Point(280, 65)
        btnPesquisar.Size = New Size(80, 30)
        AddHandler btnPesquisar.Click, AddressOf btnPesquisar_Click
        Me.Controls.Add(btnPesquisar)

        ' Título do Livro
        lblTituloLivro = New Label()
        lblTituloLivro.Text = "Título:"
        lblTituloLivro.Location = New Point(20, 120)
        lblTituloLivro.Size = New Size(80, 20)
        Me.Controls.Add(lblTituloLivro)

        txtTitulo = New TextBox()
        txtTitulo.Location = New Point(110, 120)
        txtTitulo.Size = New Size(250, 20)
        Me.Controls.Add(txtTitulo)

        ' Autor
        lblAutor = New Label()
        lblAutor.Text = "Autor:"
        lblAutor.Location = New Point(20, 160)
        lblAutor.Size = New Size(80, 20)
        Me.Controls.Add(lblAutor)

        txtAutor = New TextBox()
        txtAutor.Location = New Point(110, 160)
        txtAutor.Size = New Size(250, 20)
        Me.Controls.Add(txtAutor)

        ' Ano
        lblAno = New Label()
        lblAno.Text = "Ano:"
        lblAno.Location = New Point(20, 200)
        lblAno.Size = New Size(80, 20)
        Me.Controls.Add(lblAno)

        txtAno = New TextBox()
        txtAno.Location = New Point(110, 200)
        txtAno.Size = New Size(100, 20)
        Me.Controls.Add(txtAno)

        ' Estado
        lblEstado = New Label()
        lblEstado.Text = "Estado:"
        lblEstado.Location = New Point(20, 240)
        lblEstado.Size = New Size(80, 20)
        Me.Controls.Add(lblEstado)

        cmbEstado = New ComboBox()
        cmbEstado.Location = New Point(110, 240)
        cmbEstado.Size = New Size(150, 21)
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList
        cmbEstado.Items.AddRange(New Object() {"Disponível", "Emprestado"})
        cmbEstado.SelectedIndex = 0
        Me.Controls.Add(cmbEstado)

        ' Botões
        btnAdicionar = New Button()
        btnAdicionar.Text = "Adicionar"
        btnAdicionar.Location = New Point(20, 290)
        btnAdicionar.Size = New Size(100, 30)
        AddHandler btnAdicionar.Click, AddressOf btnAdicionar_Click
        Me.Controls.Add(btnAdicionar)

        btnEditar = New Button()
        btnEditar.Text = "Editar"
        btnEditar.Location = New Point(130, 290)
        btnEditar.Size = New Size(100, 30)
        btnEditar.Enabled = False
        AddHandler btnEditar.Click, AddressOf btnEditar_Click
        Me.Controls.Add(btnEditar)

        btnEliminar = New Button()
        btnEliminar.Text = "Eliminar"
        btnEliminar.Location = New Point(240, 290)
        btnEliminar.Size = New Size(100, 30)
        btnEliminar.Enabled = False
        btnEliminar.BackColor = Color.LightCoral
        AddHandler btnEliminar.Click, AddressOf btnEliminar_Click
        Me.Controls.Add(btnEliminar)

        btnLimpar = New Button()
        btnLimpar.Text = "Limpar"
        btnLimpar.Location = New Point(350, 290)
        btnLimpar.Size = New Size(100, 30)
        AddHandler btnLimpar.Click, AddressOf btnLimpar_Click
        Me.Controls.Add(btnLimpar)

        ' DataGridView
        dgvLivros = New DataGridView()
        dgvLivros.Location = New Point(20, 340)
        dgvLivros.Size = New Size(840, 230)
        dgvLivros.ReadOnly = True
        dgvLivros.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLivros.AllowUserToAddRows = False
        dgvLivros.MultiSelect = False
        dgvLivros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddHandler dgvLivros.SelectionChanged, AddressOf dgvLivros_SelectionChanged
        Me.Controls.Add(dgvLivros)

        ' Mensagem
        lblMensagem = New Label()
        lblMensagem.Location = New Point(20, 580)
        lblMensagem.Size = New Size(840, 30)
        lblMensagem.ForeColor = Color.Red
        Me.Controls.Add(lblMensagem)
    End Sub

    Private Sub LoadLivros()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String = "SELECT id, titulo, autor, ano, estado, data_registo FROM livros ORDER BY titulo"
                    Dim adapter As New MySqlDataAdapter(query, conn)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    dgvLivros.DataSource = table

                    ' Configurar cabeçalhos das colunas
                    If dgvLivros.Columns.Count > 0 Then
                        dgvLivros.Columns(0).HeaderText = "ID"
                        dgvLivros.Columns(1).HeaderText = "Título"
                        dgvLivros.Columns(2).HeaderText = "Autor"
                        dgvLivros.Columns(3).HeaderText = "Ano"
                        dgvLivros.Columns(4).HeaderText = "Estado"
                        dgvLivros.Columns(5).HeaderText = "Data de Registo"
                    End If
                End If
            End Using
        Catch ex As Exception
            lblMensagem.Text = "Erro ao carregar livros: " & ex.Message
        End Try
    End Sub

    Private Sub btnPesquisar_Click(sender As Object, e As EventArgs)
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String = "SELECT id, titulo, autor, ano, estado, data_registo FROM livros " & 
                                        "WHERE titulo LIKE @termo OR autor LIKE @termo ORDER BY titulo"
                    
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@termo", "%" & txtPesquisa.Text.Trim() & "%")
                        
                        Dim adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        dgvLivros.DataSource = table

                        If table.Rows.Count = 0 Then
                            lblMensagem.ForeColor = Color.Orange
                            lblMensagem.Text = "Nenhum livro encontrado com o termo de pesquisa."
                        Else
                            lblMensagem.Text = String.Empty
                        End If
                    End Using
                End If
            End Using
        Catch ex As Exception
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "Erro ao pesquisar livros: " & ex.Message
        End Try
    End Sub

    Private Sub btnAdicionar_Click(sender As Object, e As EventArgs)
        If ValidarCampos() Then
            Try
                Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                    If conn IsNot Nothing Then
                        Dim query As String = "INSERT INTO livros (titulo, autor, ano, estado) VALUES (@titulo, @autor, @ano, @estado)"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text.Trim())
                            cmd.Parameters.AddWithValue("@autor", txtAutor.Text.Trim())
                            cmd.Parameters.AddWithValue("@ano", CInt(txtAno.Text))
                            cmd.Parameters.AddWithValue("@estado", cmbEstado.SelectedItem.ToString())

                            If cmd.ExecuteNonQuery() > 0 Then
                                lblMensagem.ForeColor = Color.Green
                                lblMensagem.Text = "Livro adicionado com sucesso!"
                                LimparCampos()
                                LoadLivros()
                            End If
                        End Using
                    End If
                End Using
            Catch ex As Exception
                lblMensagem.ForeColor = Color.Red
                lblMensagem.Text = "Erro ao adicionar livro: " & ex.Message
            End Try
        End If
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs)
        If currentId > 0 AndAlso ValidarCampos() Then
            Try
                Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                    If conn IsNot Nothing Then
                        Dim query As String = "UPDATE livros SET titulo = @titulo, autor = @autor, ano = @ano, estado = @estado WHERE id = @id"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@titulo", txtTitulo.Text.Trim())
                            cmd.Parameters.AddWithValue("@autor", txtAutor.Text.Trim())
                            cmd.Parameters.AddWithValue("@ano", CInt(txtAno.Text))
                            cmd.Parameters.AddWithValue("@estado", cmbEstado.SelectedItem.ToString())
                            cmd.Parameters.AddWithValue("@id", currentId)

                            If cmd.ExecuteNonQuery() > 0 Then
                                lblMensagem.ForeColor = Color.Green
                                lblMensagem.Text = "Livro atualizado com sucesso!"
                                LimparCampos()
                                LoadLivros()
                                currentId = -1
                                btnEditar.Enabled = False
                                btnEliminar.Enabled = False
                                btnAdicionar.Enabled = True
                            End If
                        End Using
                    End If
                End Using
            Catch ex As Exception
                lblMensagem.ForeColor = Color.Red
                lblMensagem.Text = "Erro ao atualizar livro: " & ex.Message
            End Try
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs)
        If currentId > 0 Then
            If MessageBox.Show("Tem certeza que deseja eliminar este livro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                        If conn IsNot Nothing Then
                            ' Verificar se o livro tem empréstimos ativos
                            Dim checkQuery As String = "SELECT COUNT(*) FROM emprestimos WHERE livro_id = @id AND status = 'Ativo'"
                            Using checkCmd As New MySqlCommand(checkQuery, conn)
                                checkCmd.Parameters.AddWithValue("@id", currentId)
                                If CInt(checkCmd.ExecuteScalar()) > 0 Then
                                    lblMensagem.ForeColor = Color.Red
                                    lblMensagem.Text = "Não é possível eliminar livro com empréstimos ativos!"
                                    Return
                                End If
                            End Using

                            Dim query As String = "DELETE FROM livros WHERE id = @id"
                            Using cmd As New MySqlCommand(query, conn)
                                cmd.Parameters.AddWithValue("@id", currentId)

                                If cmd.ExecuteNonQuery() > 0 Then
                                    lblMensagem.ForeColor = Color.Green
                                    lblMensagem.Text = "Livro eliminado com sucesso!"
                                    LimparCampos()
                                    LoadLivros()
                                    currentId = -1
                                    btnEditar.Enabled = False
                                    btnEliminar.Enabled = False
                                    btnAdicionar.Enabled = True
                                End If
                            End Using
                        End If
                    End Using
                Catch ex As Exception
                    lblMensagem.ForeColor = Color.Red
                    lblMensagem.Text = "Erro ao eliminar livro: " & ex.Message
                End Try
            End If
        End If
    End Sub

    Private Sub btnLimpar_Click(sender As Object, e As EventArgs)
        LimparCampos()
    End Sub

    Private Sub dgvLivros_SelectionChanged(sender As Object, e As EventArgs)
        If dgvLivros.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvLivros.SelectedRows(0)
            currentId = CInt(row.Cells(0).Value)
            txtTitulo.Text = row.Cells(1).Value.ToString()
            txtAutor.Text = row.Cells(2).Value.ToString()
            txtAno.Text = row.Cells(3).Value.ToString()
            cmbEstado.SelectedItem = row.Cells(4).Value.ToString()

            btnEditar.Enabled = True
            btnEliminar.Enabled = True
            btnAdicionar.Enabled = False
        End If
    End Sub

    Private Sub LimparCampos()
        txtTitulo.Clear()
        txtAutor.Clear()
        txtAno.Clear()
        txtPesquisa.Clear()
        cmbEstado.SelectedIndex = 0
        lblMensagem.Text = String.Empty
        currentId = -1
        btnEditar.Enabled = False
        btnEliminar.Enabled = False
        btnAdicionar.Enabled = True
        dgvLivros.ClearSelection()
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtTitulo.Text) Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "O campo Título é obrigatório!"
            txtTitulo.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtAutor.Text) Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "O campo Autor é obrigatório!"
            txtAutor.Focus()
            Return False
        End If

        If Not Integer.TryParse(txtAno.Text, Nothing) Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "O campo Ano deve ser um número válido!"
            txtAno.Focus()
            Return False
        End If

        Return True
    End Function
End Class