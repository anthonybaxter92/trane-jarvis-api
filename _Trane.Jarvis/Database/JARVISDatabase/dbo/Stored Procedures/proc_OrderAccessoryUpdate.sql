-- =============================================
-- Author:       Cesar Llanes
-- Modify date:  25/Feb/2025
-- Description:  Actualiza los datos de una solicitud de accesorio
-- =============================================
CREATE PROCEDURE [proc_OrderAccessoryUpdate]
(
    @OrderId             INT,
    @Applicant           VARCHAR(50),
    @ApplicantUser       VARCHAR(120),
    @DateRequested       DATETIME,
    @Ritm                VARCHAR(20),
    @RequestCoupa        VARCHAR(100),
    @ProviderName        VARCHAR(50),
    @ArticleId           INT,
    @Quantity            INT,
    @UnitCost            DECIMAL(10,2),
    @TotalCost           DECIMAL(10,2),
    @Comments            NVARCHAR(255),
    @Cpo                 VARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.OrderAccessory
    SET 
        Applicant = @Applicant,
        ApplicantUser = @ApplicantUser,
        DateRequested = @DateRequested,
        RequestCoupa = @RequestCoupa,
        ProviderName = @ProviderName,
        ArticleId = @ArticleId,
        Quantity = @Quantity,
        UnitCost = @UnitCost,
        TotalCost = @TotalCost,
        Comments = @Comments,
        Cpo = @Cpo,
        UpdatedAt = getdate()
    WHERE 
         OrderId = @OrderId;
END
GO
