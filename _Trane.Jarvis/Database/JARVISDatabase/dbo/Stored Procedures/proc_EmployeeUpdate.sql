-- =============================================
-- Author:		César Llanes
-- Create date: 08/02/2025
-- Description:	Actualizar datos del empleado.
-- =============================================
CREATE PROCEDURE dbo.proc_EmployeeUpdate
    @EmployeeId INT,
    @EmployeeName VARCHAR(50),
    @Surname VARCHAR(50),
    @Username VARCHAR(50),
    @Position VARCHAR(100),
    @RoleId INT,
    @DeletedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Actualizar la información del empleado
    UPDATE dbo.Employee
    SET 
        EmployeeName = @EmployeeName,
        Surname = @Surname,
        Username = @Username,
        Position = @Position,
        RoleId = @RoleId,
        DeletedAt = @DeletedAt,
        UpdatedAT = GETDATE() -- Se actualiza la fecha de modificación
    WHERE EmployeeId = @EmployeeId;
END;
GO
