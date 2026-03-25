--/*
--Project: Trane Jarvis
--Create Date: 07/02/2025
--Author: Cesar Llanes
--*/

--USE MASTER;
--GO
---- Drop existing database if it exists
--IF EXISTS (SELECT * FROM sys.databases WHERE name = 'JarvisDB')
--BEGIN
--    ALTER DATABASE JarvisDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--    DROP DATABASE JarvisDB;
--END;
--GO

--IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'JarvisDB')
--BEGIN
--    CREATE DATABASE JarvisDB;
--END
--GO

--USE JarvisDB;
--GO

--drop TABLE dbo.RolePermissions
--drop  TABLE dbo.Employee
--drop TABLE dbo.EmployeeRole
--drop TABLE dbo.Module

--CREATE TABLE dbo.Module (
--    ModuleId		INT IDENTITY(1,1) NOT NULL,
--    ModuleName		VARCHAR(50) NOT NULL,
--    ModuleDescription	VARCHAR(100) NOT NULL,
--    CreatedAT		DATETIME CONSTRAINT DF_Modules_CreatedAT DEFAULT(GETDATE()),
--    UpdatedAT		DATETIME CONSTRAINT DF_Modules_UpdatedAT DEFAULT(GETDATE()),
--    DeletedAt     DATETIME NULL,
--    CONSTRAINT PK_Modules_ModuleId PRIMARY KEY(ModuleId)
--);
--GO
--CREATE TABLE dbo.EmployeeRole (
--    RoleId		INT IDENTITY(1,1) NOT NULL,
--    RoleName	VARCHAR(50) NOT NULL,
--    CreatedAt	DATETIME CONSTRAINT DF_EmployeeRole_CreatedAT DEFAULT(GETDATE()),
--    UpdatedAt		DATETIME NULL,
--    DeletedAt     DATETIME NULL,
--    CONSTRAINT PK_EmployeeRole PRIMARY KEY(RoleId)
--);
--GO
--CREATE TABLE dbo.Employee (
--    EmployeeId		INT IDENTITY(1,1) NOT NULL,
--    EmployeeName	VARCHAR(50) NOT NULL,
--	Surname			VARCHAR(50) NOT NULL,
--	Username		VARCHAR(50) NOT NULL,
--	Email			VARCHAR(100) NOT NULL,
--    Position		VARCHAR(100) NOT NULL,
--    RoleId			INT NOT NULL,
--    CreatedAt		DATETIME CONSTRAINT DF_Employee_CreatedAt DEFAULT(GETDATE()),
--    UpdatedAt		DATETIME NULL,
--    DeletedAt     DATETIME NULL,
--    CONSTRAINT PK_Employee PRIMARY KEY(EmployeeId)

--);
--GO
--CREATE TABLE dbo.RolePermissions (
--    RolePermissionId	INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RolePermissions PRIMARY KEY,
--    RoleId			INT NOT NULL,
--    ModuleId		INT NOT NULL,
--    Permission		INT NOT NULL CONSTRAINT DF_RolePermissions_Permission DEFAULT(0),
--    CreatedAt		DATETIME CONSTRAINT DF_RolePermissions_CreatedAt DEFAULT(GETDATE())
--);
--GO


---- Agregar CHECK constraint para los valores permitidos en ModuleName
--ALTER TABLE dbo.Module
--    ADD CONSTRAINT CK_ModuleName_ValidValues CHECK (
--        ModuleName IN ('Dashboard', 'Compras', 'Inventarios', 'Asignaciones', 'Granular', 'Administración')
--    );



---- Agregar UNIQUE constraint en assetid para asegurar que no haya duplicados en Asset
--ALTER TABLE dbo.Asset
--    ADD CONSTRAINT UQ_AssetId UNIQUE (AssetId);

---- Agregar UNIQUE constraint para asegurar que no haya duplicados en ModuleName
--ALTER TABLE dbo.Module
--    ADD CONSTRAINT UQ_ModuleName UNIQUE (ModuleName);


--    -- Agregar CHECK constraint para los valores permitidos en RoleName
--ALTER TABLE dbo.EmployeeRole
--    ADD CONSTRAINT CK_RoleName_ValidValues CHECK (
--        RoleName IN ('Admin', 'Maestro', 'Usuario','Vista', 'RH', 'Pedidos')
--    );

---- Agregar UNIQUE constraint para asegurar que no haya duplicados en RoleName
--ALTER TABLE dbo.EmployeeRole
--    ADD CONSTRAINT UQ_RoleName UNIQUE (RoleName);


---- Constraints for dbo.Employee table
--ALTER TABLE dbo.Employee
--    ADD CONSTRAINT UQ_Employee_Email UNIQUE (Email),
--    CONSTRAINT FK_Employee_ER FOREIGN KEY (RoleId) REFERENCES dbo.EmployeeRole(RoleId);

---- Constraints for dbo.RolePermissions table
--ALTER TABLE dbo.RolePermissions
--    ADD CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.EmployeeRole(RoleId),
--    CONSTRAINT FK_RolePermissions_Modules FOREIGN KEY (ModuleId) REFERENCES dbo.Module(ModuleId);


--SET IDENTITY_INSERT dbo.Module ON;

--INSERT INTO dbo.Module (ModuleId, ModuleName, ModuleDescription) 
--VALUES (1, 'Dashboard', 'Dashboard module description');
--INSERT INTO dbo.Module (ModuleId, ModuleName, ModuleDescription) 
--VALUES (2, 'Compras', 'Compras module description');
--INSERT INTO dbo.Module (ModuleId, ModuleName, ModuleDescription) 
--VALUES (3, 'Inventarios', 'Inventarios module description');
--INSERT INTO dbo.Module (ModuleId, ModuleName, ModuleDescription) 
--VALUES (4, 'Asignaciones', 'Asignaciones module description');
--INSERT INTO dbo.Module (ModuleId, ModuleName, ModuleDescription) 
--VALUES (5, 'Granular', 'Reporta granular module description');
--INSERT INTO dbo.Module (ModuleId, ModuleName, ModuleDescription) 
--VALUES (6, 'Administración', 'Administración module description');

--SET IDENTITY_INSERT dbo.Module OFF;


--SET IDENTITY_INSERT dbo.EmployeeRole ON;

--INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (1, 'Admin');
--INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (2, 'Maestro');
--INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (3, 'Usuario');
--INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (4, 'Vista');
--INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (5, 'RH');
--INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (6, 'Pedidos');

--SET IDENTITY_INSERT dbo.EmployeeRole OFF;

--SET IDENTITY_INSERT dbo.RolePermissions ON;

---- Admin
--INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
--VALUES (17, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Dashboard'), 0);
--INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
--VALUES (18, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Compras'), 0);
--INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
--VALUES (19, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Inventarios'), 0);
--INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
--VALUES (20, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Asignaciones'), 0);
--INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
--VALUES (21, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Granular'), 0);
--INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
--VALUES (22, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Administración'), 0);


--SET IDENTITY_INSERT dbo.RolePermissions OFF;


---- Inserción de un nuevo registro en la tabla Employee
--INSERT INTO dbo.Employee (EmployeeName, Surname, Username, Email, Position, RoleId, DeletedAt)
--VALUES ('Arturo', 'Olvera', 'arturo.olvera', 'arturo.olvera@contractor.tranetechnologies.com', 'IT', 1, 1);


--INSERT INTO dbo.Employee (EmployeeName, Surname, Username, Email, Position, RoleId, DeletedAt)
--VALUES ('Jorge', 'Padrón', 'jorge.pardon', 'jorge.padron@contractor.tranetechnologies.com', 'IT', 2, 1);







--Create table Notifications
--(
--NotificationId int identity primary key,
--NotificationTypeName VARCHAR(50) not null,
----ContentBody JSON,
--IsSent BIT not null,
--CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
--)

--insert into Notifications (NotificationTypeName, IsSent) values ('Missing PO', 0)

--select * from Notifications





--NotificationType
--(
--NotificationTypeName  VARCHAR(50) not null,

--constraint NotificationTypeName check (NotificationTypeName IN ('Missing PO'))
--)
--insert into NotificationType values ('Missing PO')
