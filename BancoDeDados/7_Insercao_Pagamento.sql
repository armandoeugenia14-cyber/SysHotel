USE SysHotel;
GO
INSERT INTO dbo.Pagamento
(ReservaID,DataPagamento,Valor,MetodoPagamento,Estado)
VALUES
(2,'2026-12-13',40000.00,'Transferencia','Pago'),
(3,'2026-12-13',65000.00,'Multicaixa','Pago'),
(4,'2026-12-13',25000.00,'Dinheiro','Pendente');
GO
SELECT * FROM dbo.Pagamento;
GO