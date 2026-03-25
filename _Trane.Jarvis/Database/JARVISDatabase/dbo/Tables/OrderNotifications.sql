CREATE TABLE OrderNotifications (
    OrderNotificationId	    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderNotificationId PRIMARY KEY,
    OrderId                 INT NOT NULL,
    NotificationId          INT NOT NULL,
    Created_At		        DATETIME2 CONSTRAINT DF_OrderNotifications_CreatedAt DEFAULT(GETDATE()),
    Updated_At		        DATETIME2 CONSTRAINT DF_OrderNotifications_UpdatedAt DEFAULT(GETDATE()),
    Deleted_At		        DATETIME2,
    FOREIGN KEY (NotificationId) REFERENCES Notifications(NotificationId)
);