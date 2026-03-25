CREATE TABLE dbo.Employee (
    EmployeeId		INT IDENTITY(1,1) NOT NULL,
    EmployeeName	VARCHAR(50) NOT NULL,
	Surname			VARCHAR(50) NOT NULL,
	Username		VARCHAR(50) NOT NULL,
	Email			VARCHAR(100) NOT NULL,
    Position		VARCHAR(100) NOT NULL,
    RoleId			INT NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_Employee_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME NULL,
    DeletedAt       DATETIME NULL,
    CONSTRAINT PK_Employee PRIMARY KEY(EmployeeId)

);
GO