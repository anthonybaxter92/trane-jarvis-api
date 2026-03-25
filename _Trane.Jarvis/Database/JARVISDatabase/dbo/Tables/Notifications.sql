CREATE TABLE [dbo].[Notifications] (
    [NotificationId]       INT          IDENTITY (1, 1) NOT NULL,
    [NotificationTypeName] VARCHAR (50) NOT NULL,
    [IsSent]               BIT          NOT NULL,
    [CreatedAt]            DATETIME     NOT NULL CONSTRAINT [DF_Notifications_CreatedAt] DEFAULT (getdate()),
    PRIMARY KEY CLUSTERED ([NotificationId] ASC)
);