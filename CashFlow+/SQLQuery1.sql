CREATE DATABASE CashFlow
USE CashFlow

CREATE TABLE cashflow_Usuarios (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(100) NOT NULL UNIQUE,
    Senha NVARCHAR(255) NOT NULL
);

ALTER TABLE cashflow_ValoresUsuarios
DROP COLUMN Cartao;

SELECT * FROM cashflow_Usuarios
SELECT * FROM cashflow_ValoresUsuarios

CREATE TABLE cashflow_ValoresUsuarios (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioID INT NOT NULL,
    Total DECIMAL(18,2) DEFAULT 0,
    Lucro DECIMAL(18,2) DEFAULT 0,
    Gastos DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_ValoresUsuarios_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES cashflow_Usuarios(ID)
        ON DELETE CASCADE
);

ALTER TABLE cashflow_ValoresUsuarios
ADD Fatura DECIMAL(18,2) NOT NULL DEFAULT 0;

ALTER TABLE cashflow_Usuarios
DROP COLUMN Cartao;

SELECT name
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('cashflow_Usuarios')
  AND parent_column_id = (
      SELECT column_id
      FROM sys.columns
      WHERE object_id = OBJECT_ID('cashflow_Usuarios')
        AND name = 'Cartao'
  );

  ALTER TABLE cashflow_Usuarios
DROP CONSTRAINT DF__cashflow___Carta__5AEE82B9;

ALTER TABLE cashflow_Usuarios
DROP COLUMN Cartao;

ALTER TABLE cashflow_ValoresUsuarios
ADD Cartao BIT NOT NULL DEFAULT 0;

ALTER TABLE cashflow_Usuarios
ADD DiaZeramento INT NOT NULL DEFAULT 1;

ALTER TABLE cashflow_Usuarios
ADD ZeramentoAtivo BIT NOT NULL DEFAULT 0;


SELECT name
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('cashflow_Usuarios')
  AND parent_column_id = (
      SELECT column_id
      FROM sys.columns
      WHERE object_id = OBJECT_ID('cashflow_Usuarios')
        AND name = 'DiaZeramento'
  );

  ALTER TABLE cashflow_Usuarios
DROP CONSTRAINT DF__cashflow___DiaZe__5EBF139D;

SELECT name
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('cashflow_Usuarios')
  AND parent_column_id = (
      SELECT column_id
      FROM sys.columns
      WHERE object_id = OBJECT_ID('cashflow_Usuarios')
        AND name = 'ZeramentoAtivo'
  );

  ALTER TABLE cashflow_Usuarios
DROP CONSTRAINT DF__cashflow___Zeram__5FB337D6;

ALTER TABLE cashflow_Usuarios
DROP COLUMN DiaZeramento, ZeramentoAtivo;

CREATE TABLE cashflow_Historico (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioID INT NOT NULL,
    Nome NVARCHAR(100) NOT NULL,
    Forma NVARCHAR(20) NOT NULL CHECK (Forma IN ('Lucro', 'Gasto', 'Fatura')),
    Valor DECIMAL(18,2) NOT NULL,
    DataOperacao DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Historico_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES cashflow_Usuarios(ID)
        ON DELETE CASCADE
);