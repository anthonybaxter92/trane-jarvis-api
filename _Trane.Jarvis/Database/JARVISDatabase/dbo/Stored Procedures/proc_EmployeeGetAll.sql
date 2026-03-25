-- =============================================
-- Author:		César Llanes
-- Create date: 08/02/2025
-- Description:	Obtener empleados.
-- =============================================
CREATE PROCEDURE dbo.proc_EmployeeGetAll
AS
BEGIN
    SET NOCOUNT ON;

    -- Obtener el perfil del empleado junto con el nombre del rol por correo electrónico
    SELECT 
        e.EmployeeId,
        e.EmployeeName,
        e.Surname,
        e.Username,
        e.Email,
        e.Position,
        e.RoleId,
        er.RoleName, 
        e.DeletedAt,
        e.CreatedAt,
        e.UpdatedAt
    FROM dbo.Employee e
    INNER JOIN dbo.EmployeeRole er ON e.RoleId = er.RoleId
    WHERE e.DeletedAt IS NULL
END;
GO
