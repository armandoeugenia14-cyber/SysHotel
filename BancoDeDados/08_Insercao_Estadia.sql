USE SysHoteL;
GO

INSERT INTO dbo.Estadia
(ReservaQuartoID,DataCheckin,DataCheckout,Estado)
VALUES
(4,'20270110', '20270113', 'agendada'),
(5,'20270115', '20270118','Agendada'),
(6,'20270120', '20270123', 'Agendada')
GO
 SELECT * FROM dbo.Estadia;
 GO