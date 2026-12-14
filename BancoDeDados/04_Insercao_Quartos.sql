USE SysHotel;
INSERT INTO dbo.Quarto
(Numero,TipoQuartoID, Estado)
VALUES
('101', 1,'Disponivel'),
('102',1, 'Disponivel'),
('201',2,'Disponivel'),
('202',2,'Disponivel'),
('301',3,'Disponivel');
GO
SELECT * FROM dbo.Quarto;
GO
