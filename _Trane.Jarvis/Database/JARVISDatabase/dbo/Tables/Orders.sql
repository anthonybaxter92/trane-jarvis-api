CREATE TABLE Orders (
    OrderId			    INT IDENTITY(1,1) NOT NULL,
    OrderType  			VARCHAR(50), --Computer, Accessory
    OrderStatus 		VARCHAR(50),
    CreatedBy  			VARCHAR(50) NOT NULL,
    CreatedAt           DATETIME NOT NULL CONSTRAINT DF_Orders_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt           DATETIME NOT NULL CONSTRAINT DF_Orders_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt		    DATETIME NULL,
    CONSTRAINT PK_Orders    PRIMARY KEY(OrderId),
	CONSTRAINT CK_Orders_Type CHECK (OrderType IN ('Computadora', 'Accesorio')),
	CONSTRAINT CK_Orders_Status CHECK (OrderStatus IN ('Pendiente', 'Pendiente Parcial', 'Recibido', 'Cancelado'))
	--FOREIGN KEY (Employee_Id) REFERENCES Employee(EmployeeId)
)
GO