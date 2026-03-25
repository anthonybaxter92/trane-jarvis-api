-- =============================================
-- Author:		César Llanes
-- Create date: 08/02/2025
-- Description:	Obtener datos del empleado por email.
-- =============================================
CREATE PROCEDURE dbo.proc_EmployeeGetByEmail
    @Email VARCHAR(100)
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
		(
			SELECT
				r.RoleId,
				r.RoleName,
				(
					SELECT
						m.ModuleId,
						m.ModuleName,
						m.Description,
						a.Permission
					FROM Module m
					JOIN RolePermissions a ON m.ModuleId = a.ModuleId
					WHERE a.RoleId = r.RoleId
					FOR JSON PATH
				) AS Modules
			FOR JSON PATH, WITHOUT_ARRAY_WRAPPER
		) AS [RoleDetails]
	FROM Employee e
	JOIN EmployeeRole r ON e.RoleId = r.RoleId
    WHERE e.Email = @Email;
END;
GO
