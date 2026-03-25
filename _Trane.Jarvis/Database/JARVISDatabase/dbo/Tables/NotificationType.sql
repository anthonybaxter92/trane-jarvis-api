CREATE TABLE [dbo].[NotificationType] (
    [NotificationTypeName] VARCHAR (50) NOT NULL,
    CONSTRAINT [NotificationTypeName] CHECK ([NotificationTypeName]='Missing PO')
);