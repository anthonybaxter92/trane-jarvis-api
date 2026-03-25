CREATE TABLE [dbo].[MobileLine]
(
	[AssetId]  VARCHAR(16) NOT NULL,
	[LineNumber] [varchar](16) NULL,
	[SIM] [nvarchar](50) NOT NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NOT NULL,
	[CarrierName] [varchar](20) NOT NULL,
	[Plans] [nvarchar](50) NOT NULL,
	[MonthlyRent] [decimal](10, 2) NOT NULL,
	[Comments] [nvarchar](200) NOT NULL,
	[StatusName] [varchar](20) NOT NULL,
	[CreatedAt] [datetime] NOT NULL CONSTRAINT [DF_MobileLine_CreatedAt]  DEFAULT (getdate()),
	[UpdatedAt] [datetime] NULL,
	[DeletedAt] [datetime] NULL,
 CONSTRAINT [PK_MobileLine] PRIMARY KEY CLUSTERED 
(
	AssetId ASC
))

