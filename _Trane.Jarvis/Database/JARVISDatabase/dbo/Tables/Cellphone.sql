CREATE TABLE Cellphone (
    AssetId  VARCHAR(16) NOT NULL,
    BrandName VARCHAR(50) NOT NULL,
    ModelName VARCHAR(50) NOT NULL,
    Capacity INT NOT NULL,
    SerialNumber NVARCHAR(50) NOT NULL,
    Imei VARCHAR(50) NOT NULL,
    WarrantyEndDate DATE NOT NULL,
    Comments NVARCHAR(400) NOT NULL,
    CreatedAt DATETIME NOT NULL,
    Updatedat DATETIME NOT NULL,
    DeletedAt DATETIME,
    CONSTRAINT PK_Cellphone PRIMARY KEY (AssetId)
    -- CONSTRAINT FK_Cellphones_Brand FOREIGN KEY (BrandId) REFERENCES Brands(BrandId)
    -- CONSTRAINT FK_Cellphones_Model FOREIGN KEY (ModelId) REFERENCES PcTypes(OuId)
    -- CONSTRAINT FK_Cellphones_Capacity FOREIGN KEY (CapacityId) REFERENCES Capacities(CapacityId)
);