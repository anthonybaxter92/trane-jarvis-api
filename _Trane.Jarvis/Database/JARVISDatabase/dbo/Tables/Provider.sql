CREATE TABLE [dbo].[Provider]
(
ProviderId  INT Identity(1,1) NOT NULL,
    [ProviderName]			VARCHAR(255) NOT NULL,
	[Description]	VARCHAR(255) NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_Provider_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME CONSTRAINT DF_Provider_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt		DATETIME
)
