--Use JARVISDB
--GO


SET IDENTITY_INSERT dbo.Module ON;

INSERT INTO dbo.Module (ModuleId, ModuleName, Description) 
VALUES (1, 'Dashboard', 'Dashboard module description');
INSERT INTO dbo.Module (ModuleId, ModuleName, Description) 
VALUES (2, 'Compras', 'Compras module description');
INSERT INTO dbo.Module (ModuleId, ModuleName, Description) 
VALUES (3, 'Inventarios', 'Inventarios module description');
INSERT INTO dbo.Module (ModuleId, ModuleName, Description) 
VALUES (4, 'Asignaciones', 'Asignaciones module description');
INSERT INTO dbo.Module (ModuleId, ModuleName, Description) 
VALUES (5, 'Granular', 'Reporta granular module description');
INSERT INTO dbo.Module (ModuleId, ModuleName, Description) 
VALUES (6, 'Administración', 'Administración module description');

SET IDENTITY_INSERT dbo.Module OFF;


SET IDENTITY_INSERT dbo.EmployeeRole ON;

INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (1, 'Admin');
INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (2, 'Maestro');
INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (3, 'Usuario');
INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (4, 'Vista');
INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (5, 'RH');
INSERT INTO dbo.EmployeeRole (RoleId, RoleName) VALUES (6, 'Pedidos');

SET IDENTITY_INSERT dbo.EmployeeRole OFF;

SET IDENTITY_INSERT dbo.RolePermissions ON;

-- 1 Maestro
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (1, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Maestro'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Dashboard'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (2, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Maestro'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Compras'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (3, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Maestro'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Inventarios'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (4, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Maestro'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Asignaciones'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (5, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Maestro'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Granular'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (6, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Maestro'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Administración'), 0);

-- 2 Usuario
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (7, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Usuario'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Dashboard'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (8, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Usuario'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Compras'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (9, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Usuario'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Inventarios'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (10, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Usuario'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Asignaciones'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (11, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Usuario'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Granular'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (12, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Usuario'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Administración'), 0);

-- 3 Espectador
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (13, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Vista'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Compras'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (14, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Vista'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Inventarios'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (15, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Vista'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Asignaciones'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (16, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Vista'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Administración'), 0);

-- 4 Administrador
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (17, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Compras'), 0);
INSERT INTO dbo.RolePermissions (RolePermissionId, RoleId, ModuleId, Permission) 
VALUES (18, (SELECT RoleId FROM dbo.EmployeeRole WHERE RoleName = 'Admin'), (SELECT ModuleId FROM dbo.Module WHERE [ModuleName] = 'Administración'), 0);

SET IDENTITY_INSERT dbo.RolePermissions OFF;


insert into Employee values ('Arturo', 'Olvera', 'arturo.olvera', 'arturo.olvera@contractor.tranetechnologies.com', 'IT', 1)


INSERT INTO [dbo].[AssetType] (AssetTypeId, AssetTypeName, CategoryName) VALUES
(1, 'Celulares', 'Equipos'),
(2, 'Líneas celulares', 'Equipos'),
(3, 'Accesorios', 'Equipos'),
(4, 'Computadoras', 'Equipos'),
(5, 'Handhelds', 'Equipos'),
(6, 'Cuentas de servicio', 'Equipos'),
(7, 'Otros dispositivos', 'Equipos'),
(8, 'Candados', 'Equipos'),
(9, 'Impresoras', 'Equipos'),
(10, 'Switches', 'Redes'),
(11, 'UPS', 'Redes'),
(12, 'VLANS', 'Redes'),
(13, 'Access Point', 'Redes'),
(14, 'Kronos', 'Redes'),
(15, 'IDF', 'Redes'),
(16, 'Dispositivos OT', 'Redes'),
(17, 'CCTV', 'Redes'),
(18, 'Patch panel', 'Redes');

INSERT INTO [dbo].[CatalogType] ([CatalogTypeId], [CatalogTypeName])
VALUES
    (1, 'Áreas'),
    (2, 'Capacidades móviles'),
    (3, 'Operadores'),
    (4, 'Proveedores de servicios de Internet'),
    (5, 'Marcas'),
    (6, 'Métodos de adquisición'),
    (7, 'Unidades organizacionales'),
    (8, 'Planes móviles'),
    (9, 'Proveedores'),
    (10, 'Artículos'),
    (11, 'Tipos de PC'),
    (12, 'Modelos'),
    (13, 'Plantas'),
    (14, 'Empleados'),
    (15, 'Estados de activo'),
    (16, 'Tipos de artículo');


--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Mouse','Mouse description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Cables HDMI','Cables HDMI description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Otros','Otros description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Adaptador RJ45/USB','Adaptador RJ45/USB description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Mochila','Mochila description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Diadema','Diadema description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Mouse Inalambrico','Mouse Inalambrico description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Combo TM','Combo TM description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Celular','Celular description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Tester','Tester description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Diadema Inalambrica','Diadema Inalambrica description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Bocina Jabra','Bocina Jabra description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Monitor','Monitor description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Monitor Hub','Monitor Hub description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Monitor Conference 24','Monitor Conference 24 description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Monitor Conference 34','Monitor Conference 34 description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('iPad Mini','iPad Mini description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('iPad Air','iPad Air description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('iPad Pro','iPad Pro description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Telefono IP','Telefono IP description')
--Insert into dbo.Article (ArticleName,ArticleDescription) Values('Baterias Laptop','Baterias Laptop description')

--insert into assetstatus (assetstatusid, assetstatusname) values (1, 'En uso');
--insert into assetstatus (assetstatusid, assetstatusname) values (2, 'Disponible');
--insert into assetstatus (assetstatusid, assetstatusname) values (3, 'Depot');
--insert into assetstatus (assetstatusid, assetstatusname) values (4, 'Reservado');
--insert into assetstatus (assetstatusid, assetstatusname) values (5, 'Mantenimiento');
--insert into assetstatus (assetstatusid, assetstatusname) values (6, 'Retirado');
--insert into assetstatus (assetstatusid, assetstatusname) values (7, 'Pendiente de regresar al vendedor');
--insert into assetstatus (assetstatusid, assetstatusname) values (8, 'Perdido');
--insert into assetstatus (assetstatusid, assetstatusname) values (9, 'Robado');
--insert into assetstatus (assetstatusid, assetstatusname) values (10, 'Baja');
--insert into assetstatus (assetstatusid, assetstatusname) values (11, 'Not returned');

--INSERT INTO OrderType VALUES(1,'Computadora')
--INSERT INTO OrderType VALUES(2,'Accesorio')


--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-C1','Caseta Planta 1',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-IT','Oficina IT',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-REC','Recibo Planta 1',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-SCREW','Tornillo',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-SITE','SITE Principal',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-TK1','TK 1',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-TK2','TK 2',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF1-TK3','TK 3',1)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-COM','Commercial/Fase 1',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-COPS','COPS',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-F2','Fase 2',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-LF','Large Foundation',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-LTCOM','Light Commercial',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-MAQ1','Maquinado CMM',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-MAQ2','Maquinado Staff',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-MAQ3','Maquinado Mantenimiento',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-MM1','Loop de Pruebas Scroll MM1, MM2',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF2-WRAPTOR','Wraptor',2)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF3-A','Site Planta 3',3)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF3-B','Small Foundation',3)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF3-C','Condenser',3)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF3-D','Caseta Planta 3',3)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF4-WH','Bodega P4',4)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF5-F1','Fulcrum 1',5)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF5-F2','Fulcrum 2',5)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF5-F3','Fulcrum 3',5)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF5-F4','Fulcrum 4',5)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF5-F5','Fulcrum 5',5)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF6-WH6A','Bodega 6 (A)',6)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF6-WH6B','Bodega 6 (B)',6)
--Insert into Idf (IdfName, AliasName, PlantId) Values('IDF6-WH6C','Bodega 6 (C)',6)
--GO