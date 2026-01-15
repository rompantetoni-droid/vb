-- Script SQL para criar o banco de dados da Biblioteca Escolar
-- Executar no MySQL com XAMPP

-- Criar banco de dados se não existir
CREATE DATABASE IF NOT EXISTS biblioteca_escolar;

-- Usar o banco de dados
USE biblioteca_escolar;

-- Tabela de Utilizadores
CREATE TABLE IF NOT EXISTS utilizadores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    turma VARCHAR(20) NOT NULL,
    contacto VARCHAR(20) NOT NULL,
    data_registo TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela de Livros
CREATE TABLE IF NOT EXISTS livros (
    id INT AUTO_INCREMENT PRIMARY KEY,
    titulo VARCHAR(200) NOT NULL,
    autor VARCHAR(100) NOT NULL,
    ano INT NOT NULL,
    estado ENUM('Disponível', 'Emprestado') DEFAULT 'Disponível',
    data_registo TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela de Empréstimos
CREATE TABLE IF NOT EXISTS emprestimos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    livro_id INT NOT NULL,
    utilizador_id INT NOT NULL,
    data_emprestimo DATE NOT NULL,
    data_devolucao DATE NULL,
    status ENUM('Ativo', 'Devolvido') DEFAULT 'Ativo',
    FOREIGN KEY (livro_id) REFERENCES livros(id) ON DELETE CASCADE,
    FOREIGN KEY (utilizador_id) REFERENCES utilizadores(id) ON DELETE CASCADE
);

-- Inserir dados de exemplo (opcional)
INSERT INTO utilizadores (nome, turma, contacto) VALUES 
('João Silva', '10ºA', '912345678'),
('Maria Santos', '11ºB', '923456789'),
('Pedro Costa', '12ºC', '934567890');

INSERT INTO livros (titulo, autor, ano, estado) VALUES 
('Dom Quixote', 'Miguel de Cervantes', 1605, 'Disponível'),
('Os Lusíadas', 'Luís de Camões', 1572, 'Disponível'),
('Memorial do Convento', 'José Saramago', 1982, 'Disponível'),
('A Revolução dos Bichos', 'George Orwell', 1945, 'Disponível');

SELECT 'Banco de dados criado com sucesso!' AS status;