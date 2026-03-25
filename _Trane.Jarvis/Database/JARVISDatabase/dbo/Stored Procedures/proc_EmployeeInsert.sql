-- =============================================
-- Author:		César Llanes
-- Create date: 08/02/2025
-- Description:	Registrar empleado.
-- =============================================
CREATE PROCEDURE dbo.proc_EmployeeInsert
    @EmployeeName VARCHAR(50),
    @Surname VARCHAR(50),
    @Username VARCHAR(50),
    @Email VARCHAR(100),
    @Position VARCHAR(100),
    @RoleId INT,
    @DeletedAt  DATETIME
AS
BEGIN
    -- Inserción en la tabla Employee
    INSERT INTO dbo.Employee (EmployeeName, Surname, Username, Email, Position, RoleId, DeletedAt)
    VALUES (@EmployeeName, @Surname, @Username, @Email, @Position, @RoleId, @DeletedAt);
END;
GO
