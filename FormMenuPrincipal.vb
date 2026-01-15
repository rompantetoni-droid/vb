Public Class FormMenuPrincipal
    Inherits Form

    Private lblTitulo As Label
    Private btnGestaoUtilizadores As Button
    Private btnGestaoLivros As Button
    Private btnGestaoEmprestimos As Button
    Private btnSair As Button

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Sistema de Gestão de Biblioteca Escolar"
        Me.Size = New Size(600, 400)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False

        ' Título
        lblTitulo = New Label()
        lblTitulo.Text = "Sistema de Gestão de Biblioteca Escolar"
        lblTitulo.Font = New Font("Arial", 16, FontStyle.Bold)
        lblTitulo.Location = New Point(100, 30)
        lblTitulo.Size = New Size(400, 40)
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        Me.Controls.Add(lblTitulo)

        ' Botão Gestão de Utilizadores
        btnGestaoUtilizadores = New Button()
        btnGestaoUtilizadores.Text = "Gestão de Utilizadores"
        btnGestaoUtilizadores.Location = New Point(200, 100)
        btnGestaoUtilizadores.Size = New Size(200, 40)
        btnGestaoUtilizadores.Font = New Font("Arial", 10, FontStyle.Regular)
        AddHandler btnGestaoUtilizadores.Click, AddressOf btnGestaoUtilizadores_Click
        Me.Controls.Add(btnGestaoUtilizadores)

        ' Botão Gestão de Livros
        btnGestaoLivros = New Button()
        btnGestaoLivros.Text = "Gestão de Livros"
        btnGestaoLivros.Location = New Point(200, 160)
        btnGestaoLivros.Size = New Size(200, 40)
        btnGestaoLivros.Font = New Font("Arial", 10, FontStyle.Regular)
        AddHandler btnGestaoLivros.Click, AddressOf btnGestaoLivros_Click
        Me.Controls.Add(btnGestaoLivros)

        ' Botão Gestão de Empréstimos
        btnGestaoEmprestimos = New Button()
        btnGestaoEmprestimos.Text = "Gestão de Empréstimos"
        btnGestaoEmprestimos.Location = New Point(200, 220)
        btnGestaoEmprestimos.Size = New Size(200, 40)
        btnGestaoEmprestimos.Font = New Font("Arial", 10, FontStyle.Regular)
        AddHandler btnGestaoEmprestimos.Click, AddressOf btnGestaoEmprestimos_Click
        Me.Controls.Add(btnGestaoEmprestimos)

        ' Botão Sair
        btnSair = New Button()
        btnSair.Text = "Sair"
        btnSair.Location = New Point(200, 280)
        btnSair.Size = New Size(200, 40)
        btnSair.Font = New Font("Arial", 10, FontStyle.Regular)
        btnSair.BackColor = Color.LightCoral
        AddHandler btnSair.Click, AddressOf btnSair_Click
        Me.Controls.Add(btnSair)
    End Sub

    Private Sub btnGestaoUtilizadores_Click(sender As Object, e As EventArgs)
        Dim formUtilizadores As New FormUtilizadores()
        formUtilizadores.ShowDialog()
    End Sub

    Private Sub btnGestaoLivros_Click(sender As Object, e As EventArgs)
        Dim formLivros As New FormLivros()
        formLivros.ShowDialog()
    End Sub

    Private Sub btnGestaoEmprestimos_Click(sender As Object, e As EventArgs)
        Dim formEmprestimos As New FormEmprestimos()
        formEmprestimos.ShowDialog()
    End Sub

    Private Sub btnSair_Click(sender As Object, e As EventArgs)
        If MessageBox.Show("Tem certeza que deseja sair do sistema?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class