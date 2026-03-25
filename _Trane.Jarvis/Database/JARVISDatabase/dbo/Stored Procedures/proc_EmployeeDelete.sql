-- =============================================
-- Author:		César Llanes
-- Create date: 10/02/2025
-- Description:	Actualizar datos del empleado.
-- =============================================
CREATE PROCEDURE dbo.proc_EmployeeDelete
    @EmployeeId INT,
    @DeletedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Actualizar la información del empleado
    UPDATE dbo.Employee
    SET 
        DeletedAt = @DeletedAt,
        UpdatedAT = GETDATE() -- Se actualiza la fecha de modificación
    WHERE EmployeeId = @EmployeeId;
END;
GO
