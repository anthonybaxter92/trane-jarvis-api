CREATE TABLE [dbo].[OrderType](
	[OrderTypeId] [int] NOT NULL,
	[OrderTypeName] [varchar](50) NOT NULL
 CONSTRAINT [PK_OrderType] PRIMARY KEY CLUSTERED 
(
	[OrderTypeId] ASC
))
GO
