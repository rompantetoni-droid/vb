Imports MySql.Data.MySqlClient

Public Class FormUtilizadores
    Inherits Form

    ' Componentes da interface
    Private lblTitulo As Label
    Private lblNome As Label
    Private txtNome As TextBox
    Private lblTurma As Label
    Private txtTurma As TextBox
    Private lblContacto As Label
    Private txtContacto As TextBox
    Private btnAdicionar As Button
    Private btnEditar As Button
    Private btnEliminar As Button
    Private btnLimpar As Button
    Private dgvUtilizadores As DataGridView
    Private lblMensagem As Label
    Private currentId As Integer = -1

    Public Sub New()
        InitializeComponent()
        LoadUtilizadores()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Gestão de Utilizadores"
        Me.Size = New Size(800, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Título
        lblTitulo = New Label()
        lblTitulo.Text = "Gestão de Utilizadores"
        lblTitulo.Font = New Font("Arial", 16, FontStyle.Bold)
        lblTitulo.Location = New Point(20, 20)
        lblTitulo.Size = New Size(300, 30)
        Me.Controls.Add(lblTitulo)

        ' Nome
        lblNome = New Label()
        lblNome.Text = "Nome:"
        lblNome.Location = New Point(20, 70)
        lblNome.Size = New Size(80, 20)
        Me.Controls.Add(lblNome)

        txtNome = New TextBox()
        txtNome.Location = New Point(110, 70)
        txtNome.Size = New Size(250, 20)
        Me.Controls.Add(txtNome)

        ' Turma
        lblTurma = New Label()
        lblTurma.Text = "Turma:"
        lblTurma.Location = New Point(20, 110)
        lblTurma.Size = New Size(80, 20)
        Me.Controls.Add(lblTurma)

        txtTurma = New TextBox()
        txtTurma.Location = New Point(110, 110)
        txtTurma.Size = New Size(100, 20)
        Me.Controls.Add(txtTurma)

        ' Contacto
        lblContacto = New Label()
        lblContacto.Text = "Contacto:"
        lblContacto.Location = New Point(20, 150)
        lblContacto.Size = New Size(80, 20)
        Me.Controls.Add(lblContacto)

        txtContacto = New TextBox()
        txtContacto.Location = New Point(110, 150)
        txtContacto.Size = New Size(150, 20)
        Me.Controls.Add(txtContacto)

        ' Botões
        btnAdicionar = New Button()
        btnAdicionar.Text = "Adicionar"
        btnAdicionar.Location = New Point(20, 190)
        btnAdicionar.Size = New Size(100, 30)
        AddHandler btnAdicionar.Click, AddressOf btnAdicionar_Click
        Me.Controls.Add(btnAdicionar)

        btnEditar = New Button()
        btnEditar.Text = "Editar"
        btnEditar.Location = New Point(130, 190)
        btnEditar.Size = New Size(100, 30)
        btnEditar.Enabled = False
        AddHandler btnEditar.Click, AddressOf btnEditar_Click
        Me.Controls.Add(btnEditar)

        btnEliminar = New Button()
        btnEliminar.Text = "Eliminar"
        btnEliminar.Location = New Point(240, 190)
        btnEliminar.Size = New Size(100, 30)
        btnEliminar.Enabled = False
        btnEliminar.BackColor = Color.LightCoral
        AddHandler btnEliminar.Click, AddressOf btnEliminar_Click
        Me.Controls.Add(btnEliminar)

        btnLimpar = New Button()
        btnLimpar.Text = "Limpar"
        btnLimpar.Location = New Point(350, 190)
        btnLimpar.Size = New Size(100, 30)
        AddHandler btnLimpar.Click, AddressOf btnLimpar_Click
        Me.Controls.Add(btnLimpar)

        ' DataGridView
        dgvUtilizadores = New DataGridView()
        dgvUtilizadores.Location = New Point(20, 240)
        dgvUtilizadores.Size = New Size(740, 280)
        dgvUtilizadores.ReadOnly = True
        dgvUtilizadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUtilizadores.AllowUserToAddRows = False
        dgvUtilizadores.MultiSelect = False
        dgvUtilizadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddHandler dgvUtilizadores.SelectionChanged, AddressOf dgvUtilizadores_SelectionChanged
        Me.Controls.Add(dgvUtilizadores)

        ' Mensagem
        lblMensagem = New Label()
        lblMensagem.Location = New Point(20, 530)
        lblMensagem.Size = New Size(740, 30)
        lblMensagem.ForeColor = Color.Red
        Me.Controls.Add(lblMensagem)
    End Sub

    Private Sub LoadUtilizadores()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn IsNot Nothing Then
                    Dim query As String = "SELECT id, nome, turma, contacto, data_registo FROM utilizadores ORDER BY nome"
                    Dim adapter As New MySqlDataAdapter(query, conn)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    dgvUtilizadores.DataSource = table

                    ' Configurar cabeçalhos das colunas
                    If dgvUtilizadores.Columns.Count > 0 Then
                        dgvUtilizadores.Columns(0).HeaderText = "ID"
                        dgvUtilizadores.Columns(1).HeaderText = "Nome"
                        dgvUtilizadores.Columns(2).HeaderText = "Turma"
                        dgvUtilizadores.Columns(3).HeaderText = "Contacto"
                        dgvUtilizadores.Columns(4).HeaderText = "Data de Registo"
                    End If
                End If
            End Using
        Catch ex As Exception
            lblMensagem.Text = "Erro ao carregar utilizadores: " & ex.Message
        End Try
    End Sub

    Private Sub btnAdicionar_Click(sender As Object, e As EventArgs)
        If ValidarCampos() Then
            Try
                Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                    If conn IsNot Nothing Then
                        Dim query As String = "INSERT INTO utilizadores (nome, turma, contacto) VALUES (@nome, @turma, @contacto)"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                            cmd.Parameters.AddWithValue("@turma", txtTurma.Text.Trim())
                            cmd.Parameters.AddWithValue("@contacto", txtContacto.Text.Trim())

                            If cmd.ExecuteNonQuery() > 0 Then
                                lblMensagem.ForeColor = Color.Green
                                lblMensagem.Text = "Utilizador adicionado com sucesso!"
                                LimparCampos()
                                LoadUtilizadores()
                            End If
                        End Using
                    End If
                End Using
            Catch ex As Exception
                lblMensagem.ForeColor = Color.Red
                lblMensagem.Text = "Erro ao adicionar utilizador: " & ex.Message
            End Try
        End If
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs)
        If currentId > 0 AndAlso ValidarCampos() Then
            Try
                Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                    If conn IsNot Nothing Then
                        Dim query As String = "UPDATE utilizadores SET nome = @nome, turma = @turma, contacto = @contacto WHERE id = @id"
                        Using cmd As New MySqlCommand(query, conn)
                            cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim())
                            cmd.Parameters.AddWithValue("@turma", txtTurma.Text.Trim())
                            cmd.Parameters.AddWithValue("@contacto", txtContacto.Text.Trim())
                            cmd.Parameters.AddWithValue("@id", currentId)

                            If cmd.ExecuteNonQuery() > 0 Then
                                lblMensagem.ForeColor = Color.Green
                                lblMensagem.Text = "Utilizador atualizado com sucesso!"
                                LimparCampos()
                                LoadUtilizadores()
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
                lblMensagem.Text = "Erro ao atualizar utilizador: " & ex.Message
            End Try
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs)
        If currentId > 0 Then
            If MessageBox.Show("Tem certeza que deseja eliminar este utilizador?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Try
                    Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                        If conn IsNot Nothing Then
                            ' Verificar se o utilizador tem empréstimos ativos
                            Dim checkQuery As String = "SELECT COUNT(*) FROM emprestimos WHERE utilizador_id = @id AND status = 'Ativo'"
                            Using checkCmd As New MySqlCommand(checkQuery, conn)
                                checkCmd.Parameters.AddWithValue("@id", currentId)
                                If CInt(checkCmd.ExecuteScalar()) > 0 Then
                                    lblMensagem.ForeColor = Color.Red
                                    lblMensagem.Text = "Não é possível eliminar utilizador com empréstimos ativos!"
                                    Return
                                End If
                            End Using

                            Dim query As String = "DELETE FROM utilizadores WHERE id = @id"
                            Using cmd As New MySqlCommand(query, conn)
                                cmd.Parameters.AddWithValue("@id", currentId)

                                If cmd.ExecuteNonQuery() > 0 Then
                                    lblMensagem.ForeColor = Color.Green
                                    lblMensagem.Text = "Utilizador eliminado com sucesso!"
                                    LimparCampos()
                                    LoadUtilizadores()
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
                    lblMensagem.Text = "Erro ao eliminar utilizador: " & ex.Message
                End Try
            End If
        End If
    End Sub

    Private Sub btnLimpar_Click(sender As Object, e As EventArgs)
        LimparCampos()
    End Sub

    Private Sub dgvUtilizadores_SelectionChanged(sender As Object, e As EventArgs)
        If dgvUtilizadores.SelectedRows.Count > 0 Then
            Dim row As DataGridViewRow = dgvUtilizadores.SelectedRows(0)
            currentId = CInt(row.Cells(0).Value)
            txtNome.Text = row.Cells(1).Value.ToString()
            txtTurma.Text = row.Cells(2).Value.ToString()
            txtContacto.Text = row.Cells(3).Value.ToString()

            btnEditar.Enabled = True
            btnEliminar.Enabled = True
            btnAdicionar.Enabled = False
        End If
    End Sub

    Private Sub LimparCampos()
        txtNome.Clear()
        txtTurma.Clear()
        txtContacto.Clear()
        lblMensagem.Text = String.Empty
        currentId = -1
        btnEditar.Enabled = False
        btnEliminar.Enabled = False
        btnAdicionar.Enabled = True
        dgvUtilizadores.ClearSelection()
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtNome.Text) Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "O campo Nome é obrigatório!"
            txtNome.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtTurma.Text) Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "O campo Turma é obrigatório!"
            txtTurma.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtContacto.Text) Then
            lblMensagem.ForeColor = Color.Red
            lblMensagem.Text = "O campo Contacto é obrigatório!"
            txtContacto.Focus()
            Return False
        End If

        Return True
    End Function
End Class