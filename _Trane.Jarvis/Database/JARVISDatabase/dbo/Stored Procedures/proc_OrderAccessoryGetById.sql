CREATE PROCEDURE [dbo].[proc_OrderAccessoryGetById]
	    @OrderId INT
AS
BEGIN
 
     SELECT  
        O.OrderId,
        RTRIM(E.EmployeeName) + ' ' + E.Surname  AS Applicant,
		--O.Applicant,			--a. Solicitante de TI
		--AO.ApplicantUser,		--b Usuario Solicitante (Nombre) 
		RTRIM(EA.EmployeeName) + ' ' + EA.Surname  AS ApplicantUser,
		AO.DateRequested,		--c. Fecha  de solicitud (Fecha) 
		AO.Ritm,				--d . RITM (alfanumérico) 
		AO.RequestCoupa,		--e. Request Coupa (Número) 
		AO.ProviderName,		--f. Proveedor (Catálogo) 
		A.ArticleName			, --g. Artículo (Catálogo) 
		AO.Quantity,			--h. Cantidad (Número)
		AO.UnitCost,			--i. Costo ($MXN)
		AO.TotalCost,			--j. Total (Costo X Cantidad)
		AO.Comments,			--k. Comentarios
		AO.CPO					--CPO recibido
    FROM 
        Orders AS O 
		INNER JOIN OrderAccessory AO	ON O.OrderId = AO.OrderId
		INNER JOIN Article A		    ON AO.ArticleId = A.ArticleId
		INNER JOIN Employee E			ON AO.Applicant = E.Username
		INNER JOIN Employee EA			ON AO.ApplicantUser = EA.Username
    WHERE
        (O.DeletedAt IS NULL AND AO.DeletedAt IS NULL)
    AND 
        O.OrderId = @OrderId;
END
GO