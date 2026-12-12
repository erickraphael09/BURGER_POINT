
SET FOREIGN_KEY_CHECKS = 0;
DROP DATABASE IF EXISTS burger_point;

CREATE DATABASE burger_point
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE burger_point;

-- ------------------------------------------------------------
-- ESTRUTURA
-- ------------------------------------------------------------

CREATE TABLE IF NOT EXISTS categoria (
    id_categoria INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS produto (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(80) NOT NULL,
    descricao VARCHAR(150),
    preco DECIMAL(8,2) NOT NULL,
    id_categoria INT NOT NULL,
    imagem VARCHAR(100),                       
    disponivel BOOLEAN NOT NULL DEFAULT TRUE,  
    FOREIGN KEY (id_categoria) REFERENCES categoria(id_categoria)
);

CREATE TABLE IF NOT EXISTS cliente (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    telefone VARCHAR(15),
    email VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS funcionario (
    id_funcionario INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cargo VARCHAR(50) NOT NULL
);


CREATE TABLE IF NOT EXISTS pedido (
    id_pedido INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT NULL,
    id_funcionario INT NULL,
    data_pedido DATETIME NOT NULL,
    status VARCHAR(20) NOT NULL,
    total DECIMAL(8,2) NOT NULL,
    FOREIGN KEY (id_cliente) REFERENCES cliente(id_cliente),
    FOREIGN KEY (id_funcionario) REFERENCES funcionario(id_funcionario)
);


CREATE TABLE IF NOT EXISTS item_pedido (
    id_item INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    id_produto INT NOT NULL,
    quantidade INT NOT NULL,
    preco_unitario DECIMAL(8,2) NOT NULL,
    FOREIGN KEY (id_pedido) REFERENCES pedido(id_pedido),
    FOREIGN KEY (id_produto) REFERENCES produto(id_produto)
);

CREATE TABLE IF NOT EXISTS pagamento (
    id_pagamento INT AUTO_INCREMENT PRIMARY KEY,
    id_pedido INT NOT NULL,
    forma VARCHAR(20) NOT NULL,
    valor DECIMAL(8,2) NOT NULL,
    FOREIGN KEY (id_pedido) REFERENCES pedido(id_pedido)
);

-- ------------------------------------------------------------
-- Dqdos
-- ------------------------------------------------------------

INSERT INTO categoria (nome) VALUES
('Hambúrgueres'), ('Acompanhamentos'), ('Bebidas'), ('Sobremesas');

INSERT INTO produto (nome, descricao, preco, id_categoria, imagem) VALUES
('X-Burger', 'Pão, hambúrguer, queijo', 18.00, 1, 'cheeseburger'),
('X-Bacon', 'Pão, hambúrguer, queijo e bacon', 22.00, 1, 'baconburger'),
('X-Salada', 'Pão, hambúrguer, queijo, alface e tomate', 20.00, 1, 'burgerwithsalad'),
('Duplo Cheddar', 'Dois hambúrgueres com cheddar', 28.50, 1, 'doublecheeseburger'),
('Batata Frita', 'Porção média', 12.00, 2, 'frenchfries'),
('Onion Rings', 'Anéis de cebola empanados', 14.00, 2, 'onionrings'),
('Nuggets', '10 unidades', 15.00, 2, 'chickennuggets'),
('Refrigerante Lata', '350ml', 6.00, 3, 'sodacan'),
('Suco Natural', '400ml', 8.50, 3, 'orangejuice'),
('Milkshake', 'Chocolate, morango ou baunilha', 16.00, 3, 'milkshake'),
('Sorvete', 'Casquinha', 9.00, 4, 'icecreamcone'),
('Brownie', 'Com calda de chocolate', 11.00, 4, 'chocolatebrownie');

INSERT INTO cliente (nome, telefone, email) VALUES
('Carlos Silva', '11999990001', 'carlos@email.com'),
('Ana Souza', '11999990002', 'ana@email.com'),
('Bruno Lima', '11999990003', 'bruno@email.com'),
('Mariana Costa', '11999990004', 'mariana@email.com'),
('Rafael Santos', '11999990005', 'rafael@email.com');

INSERT INTO funcionario (nome, cargo) VALUES
('Paulo Mendes', 'Atendente'),
('Fernanda Rocha', 'Caixa'),
('João Pereira', 'Chapeiro');

INSERT INTO pedido (id_cliente, id_funcionario, data_pedido, status, total) VALUES
(1, 1, '2026-12-01 12:15:00', 'Entregue', 60.00),
(2, 2, '2026-12-01 13:00:00', 'Entregue', 44.50),
(3, 1, '2026-12-02 19:30:00', 'Entregue', 44.50),
(4, 2, '2026-12-03 20:10:00', 'Preparando', 78.00),
(5, 1, '2026-12-04 18:45:00', 'Pendente', 27.00);

INSERT INTO item_pedido (id_pedido, id_produto, quantidade, preco_unitario) VALUES
(1, 1, 2, 18.00), (1, 5, 1, 12.00), (1, 8, 2, 6.00),
(2, 4, 1, 28.50), (2, 10, 1, 16.00),
(3, 2, 1, 22.00), (3, 6, 1, 14.00), (3, 9, 1, 8.50),
(4, 3, 2, 20.00), (4, 7, 1, 15.00), (4, 8, 2, 6.00), (4, 12, 1, 11.00),
(5, 1, 1, 18.00), (5, 11, 1, 9.00);

INSERT INTO pagamento (id_pedido, forma, valor) VALUES
(1, 'Pix', 60.00),
(2, 'Cartão', 44.50),
(3, 'Dinheiro', 44.50),
(4, 'Cartão', 78.00),
(5, 'Pix', 27.00);

SET FOREIGN_KEY_CHECKS = 1;