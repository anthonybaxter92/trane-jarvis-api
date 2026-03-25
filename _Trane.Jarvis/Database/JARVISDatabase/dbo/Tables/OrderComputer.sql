CREATE TABLE OrderComputer (
    OrderId INT NOT NULL,
    OrderDate DATE NOT NULL,
    Request NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    PcTypeName VARCHAR(50) NOT NULL,
    UnitCost DECIMAL(10,2) NOT NULL,
    TotalCost DECIMAL(10,2) NOT NULL,
    ReplacedAssetTag NVARCHAR(50) NULL,
    Eta DATE NOT NULL,
    Comments NVARCHAR(300) NOT NULL,
    Po NVARCHAR(100) NULL,
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NOT NULL,
    DeletedAt DATETIME NULL
 );