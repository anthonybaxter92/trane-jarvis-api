CREATE PROCEDURE [dbo].[proc_OrderAccessoryGetAll]
AS

BEGIN

	SET NOCOUNT ON;
    
    SELECT  
        O.OrderId,
        --RTRIM(E.EmployeeName) + ' ' + E.Surname  AS Applicant,
		Applicant,
		--O.Applicant,			--a. Solicitante de TI
		AO.ApplicantUser,		--b Usuario Solicitante (Nombre) CAMPO ABIERTO
		AO.DateRequested,		--c. Fecha  de solicitud (Fecha) 
		AO.Ritm,				--d . RITM (alfanumérico) 
		AO.RequestCoupa,		--e. Request Coupa (Número) 
		AO.ProviderName,		--f. Proveedor (Catálogo) 
		A.ArticleName			, --g. Artículo (Catálogo) 
		AO.Quantity,			--h. Cantidad (Número)
		AO.UnitCost,			--i. Costo ($MXN)
		AO.TotalCost,			--j. Total (Costo X Cantidad)
		AO.Comments,			--k. Comentarios
		AO.Cpo					--CPO recibido
    FROM 
        Orders AS O 
		INNER JOIN OrderAccessory AO	ON O.OrderId = AO.OrderId
		INNER JOIN Article A		    ON AO.ArticleId = A.ArticleId
		INNER JOIN Employee E			ON AO.Applicant = E.Username
    WHERE
        (O.DeletedAt IS NULL AND AO.DeletedAt IS NULL)
    
END
GO
