CREATE TABLE [dbo].[OrderAccessory]
(
    OrderId                 INT NOT NULL,
    Applicant               VARCHAR(50) NOT NULL,
    ApplicantUser           VARCHAR(120) NOT NULL,
    DateRequested           DATETIME NOT NULL,
    Ritm                    VARCHAR(20) NOT NULL,
    RequestCoupa            VARCHAR(100) NOT NULL,
    Quantity                INT NOT NULL,
    UnitCost                DECIMAL(10,2) NOT NULL,
    TotalCost               DECIMAL(10,2) NOT NULL,
    Comments                NVARCHAR(255) NOT NULL,
    Cpo                     VARCHAR(100) NOT NULL,
    ProviderName            VARCHAR(50) NOT NULL,
    ArticleId               INT NOT NULL,
    CreatedAt               DATETIME NOT NULL CONSTRAINT DF_OrderAccessory_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt               DATETIME NOT NULL CONSTRAINT DF_OrderAccessory_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt               DATETIME NULL,
    CONSTRAINT              PK_OrderAccessory PRIMARY KEY (OrderId)
 --   ,
    --FOREIGN KEY (Provider_Id) REFERENCES Providers(Provider_Id),
    --FOREIGN KEY (Article_Type_Id) REFERENCES Article_Types(Article_Type_Id),
    --FOREIGN KEY (Order_Id) REFERENCES Orders(Order_Id)
)
GO