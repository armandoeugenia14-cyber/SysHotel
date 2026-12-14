USE SysHotel;
DELETE FROM dbo.TipoQuarto
WHERE TipoQuartoID IN (4,5,6);
SELECT * FROM dbo.TipoQuarto;