USE SysHotel;
GO
INSERT INTO dbo.TipoQuarto
( Nome, Descricao, PrecoPorNoite)
VALUES
('Individual','Quarto para uma pessoa',25000),
('Duplo','Quarto para duas pessoas',40000),
('Suite','Quarto de Categoria Superior', 65000);
GO
SELECT * FROM dbo.TipoQuarto;
GO