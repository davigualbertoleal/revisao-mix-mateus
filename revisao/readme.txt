# 🛒 PDV Mix Mateus - Sistema de Vendas

Sistema de Ponto de Venda (PDV) desenvolvido em C# (Windows Forms) com banco de dados MySQL, simulando o fluxo de caixa do Mix Mateus.

---

## 📋 Pré-requisitos

Para rodar este projeto, você precisa ter instalado:
1.  **.NET SDK** (Versão 6.0, 7.0 ou 8.0)
2.  **MySQL Server** (XAMPP ou Workbench)
3.  **VS Code** (ou Visual Studio)

---

## 🗄️ Configuração do Banco de Dados

Antes de rodar, execute o script abaixo no seu MySQL Workbench ou phpMyAdmin para criar o banco e os dados iniciais.

CREATE DATABASE IF NOT EXISTS filarapida
CHARACTER SET utf8mb4
COLLATE utf8mb4_general_ci;

USE filarapida;

CREATE TABLE usuarios (
  usuarioID INT AUTO_INCREMENT PRIMARY KEY,
  nomeUsuario VARCHAR(80) NOT NULL,
  loginUsuario VARCHAR(40) NOT NULL UNIQUE,
  senhaHash VARCHAR(255) NOT NULL,
  perfilUsuario ENUM('ADMIN','ATENDENTE') NOT NULL DEFAULT 'ATENDENTE',
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  criadoEm DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE produtos (
  produtoID INT AUTO_INCREMENT PRIMARY KEY,
  nomeProduto VARCHAR(80) NOT NULL,
  precoProduto DECIMAL(10,2) NOT NULL,
  ativo TINYINT(1) NOT NULL DEFAULT 1,
  criadoEm DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE pedidos (
    pedidoID INT AUTO_INCREMENT PRIMARY KEY,
    usuarioID INT NOT NULL,
    dataPedido DATETIME NOT NULL,  -- <--- A COLUNA QUE FALTAVA
    valorTotal DECIMAL(10,2),
    FOREIGN KEY (usuarioID) REFERENCES usuarios(usuarioID)
);

CREATE TABLE pedidoitens (
    itemID INT AUTO_INCREMENT PRIMARY KEY,
    pedidoID INT NOT NULL,
    produtoID INT NOT NULL,
    quantidade INT NOT NULL,
    valorUnitario DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (pedidoID) REFERENCES pedidos(pedidoID),
    FOREIGN KEY (produtoID) REFERENCES produtos(produtoID)
);

INSERT INTO usuarios (nomeUsuario, loginUsuario, senhaHash, perfilUsuario) VALUES 
('Administrador', 'admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'ADMIN'),
('João Atendente', 'at1', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'ATENDENTE'),
('Tiago Souza Andrade', 'at2', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'ATENDENTE');

INSERT INTO produtos (nomeProduto, precoProduto) VALUES 
('Coxinha de Frango', 7.50),
('Pão de Queijo', 5.00),
('Coca-Cola Lata 350ml', 6.00),
('Suco Natural', 8.50),
('Bolo de Chocolate (Fatia)', 9.00);

INSERT INTO pedidos (usuarioID, totalOedido, criadoEm) VALUES 
(2, 18.50, '2023-10-01 10:00:00');

INSERT INTO pedidoItens (pedidoID, produtoID, quantidade, precoUnitario) VALUES 
(1, 1, 1, 7.50), -- 1x Coxinha
(1, 3, 1, 6.00), -- 1x Coca
(1, 2, 1, 5.00); -- 1x Pão de Queijo


⚙️ Configuração da Conexão
Verifique se a string de conexão no arquivo Dados/Db.cs corresponde ao seu MySQL local. O padrão configurado é:

C#
Server=localhost;Uid=root;Pwd=;Database=filarapida;
Se o seu MySQL tiver senha, altere o campo Pwd=.

🚀 Como Rodar o Projeto
Abra o terminal na pasta do projeto (revisaoAPI).

Limpe os arquivos temporários e compile o projeto com os comandos:

"dotnet clean"
"dotnet build"

Execute a aplicação:

"dotnet run"

🔐 Dados de Acesso
Utilize as credenciais abaixo para acessar o sistema:

Login: admin
Senha: admin

ou

login: at1
Senha: admin

ou

login: at2
Senha: admin

🛠️ Funcionalidades
Login: Autenticação segura com Hash SHA256.

Cardápio Visual: Listagem de produtos vindos do banco de dados.

Carrinho de Compras: Adição de itens e cálculo automático do total.

Finalização: Gravação da venda (Cabeçalho e Itens) no banco de dados MySQL com transação (Commit/Rollback).

Relatório de Compras: Mostra dos dados das vendas efetuadas (apenas para admins)
