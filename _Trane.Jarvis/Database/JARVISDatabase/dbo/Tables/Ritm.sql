CREATE TABLE [dbo].[Ritm]
(
	RitmId		INT IDENTITY(1,1),
    OrderId		INT NOT NULL,
    RitmName	NVARCHAR(100) NOT NULL,
    StatusRitm  BIT NOT NULL,
    CONSTRAINT PK_RITM PRIMARY KEY (RitmId)
    --, FOREIGN KEY REFERENCES ComputerOrder(OrderId),
)