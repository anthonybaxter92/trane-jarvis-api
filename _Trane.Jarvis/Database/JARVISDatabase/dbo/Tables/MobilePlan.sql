CREATE TABLE MobilePlan (
    MobilePlanId INT IDENTITY,
    MobilePlanName VARCHAR(100) NOT NULL,    -- Ej: '499 Advance', '599 Advance'
    Description NVARCHAR(255),
    CreatedAt		DATETIME CONSTRAINT DF_MobilePlan_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME CONSTRAINT DF_MobilePlan_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt		DATETIME

);
