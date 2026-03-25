CREATE TABLE MobileCapacity (
    MobileCapacityId INT Identity(1,1) NOT NULL,
    MobileCapacityName VARCHAR(10) NOT NULL, -- Ej: '128GB', '256GB'
	Description NVARCHAR(255) NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_MobileCapacityCreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME CONSTRAINT DF_MobileCapacityUpdatedAt DEFAULT(GETDATE()),
    DeletedAt		DATETIME
    CONSTRAINT PK_MobileCapacity PRIMARY KEY (MobileCapacityName)
);
