-- =============================================
-- Author:		César Llanes
-- Create date: 08/02/2025
-- Description:	Obtener datos del empleado por Id.
-- =============================================
CREATE PROCEDURE dbo.proc_EmployeeGetById
    @Id Int 
AS
BEGIN
    SET NOCOUNT ON;

    -- Obtener mi perfil junto con el nombre del rol por correo electrónico
	SELECT
		e.EmployeeId,
		e.UserName,
		e.Email,
		e.EmployeeName,
		e.Surname,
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
		) AS [Role]
	FROM Employee e
	JOIN EmployeeRole r ON e.RoleId = r.RoleId
    WHERE e.EmployeeId = @Id;
END;
GO
