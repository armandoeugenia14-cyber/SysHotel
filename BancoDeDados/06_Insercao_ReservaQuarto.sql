USE SysHotel;
GO
INSERT INTO dbo.ReservaQuarto
(ReservaID,QuartoID,PrecoPorNoite)
VALUES
(2,1,25000),
(3,3,40000),
(4,5,65000);

GO

SELECT * FROM dbo.ReservaQuarto;
GO
