 USE SysHotel;
 GO
 INSERT INTO dbo.Reserva
 (HospedeID,DataReserva,DataEntrada,Datasaida,Estado)
 VALUES
 (1,'2026-12-13',' 2027-01-10','2027-01-13', 'Confirmada'),
 (2,'2026-12-13','2027-01-15','2027-01-18', 'Confirmada'),
 (3,'2026-12-13','2027-01-20','2027-01-23','Pendente')
 GO

 SELECT * FROM dbo.Reserva;
 GO