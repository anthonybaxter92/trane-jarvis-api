-- Agregar CHECK constraint para los valores permitidos en ModuleName
ALTER TABLE dbo.Module
    ADD CONSTRAINT CK_ModuleName_ValidValues CHECK (
        ModuleName IN ('Dashboard', 'Compras', 'Inventarios', 'Asignaciones', 'Granular', 'Administración')
    );

-- Agregar UNIQUE constraint para asegurar que no haya duplicados en ModuleName
ALTER TABLE dbo.Module
    ADD CONSTRAINT UQ_ModuleName UNIQUE (ModuleName);


    -- Agregar CHECK constraint para los valores permitidos en RoleName
ALTER TABLE dbo.EmployeeRole
    ADD CONSTRAINT CK_RoleName_ValidValues CHECK (
        RoleName IN ('Admin', 'Maestro', 'Usuario', 'Vista', 'RH', 'Pedidos')
    );

-- Agregar UNIQUE constraint para asegurar que no haya duplicados en RoleName
ALTER TABLE dbo.EmployeeRole
    ADD CONSTRAINT UQ_RoleName UNIQUE (RoleName);


-- Constraints for dbo.Employee table
ALTER TABLE dbo.Employee
    ADD CONSTRAINT UQ_Employee_Email UNIQUE (Email),
    CONSTRAINT FK_Employee_ER FOREIGN KEY (RoleId) REFERENCES dbo.EmployeeRole(RoleId);

-- Constraints for dbo.RolePermissions table
ALTER TABLE dbo.RolePermissions
    ADD CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.EmployeeRole(RoleId),
    CONSTRAINT FK_RolePermissions_Modules FOREIGN KEY (ModuleId) REFERENCES dbo.Module(ModuleId);

-- Constraints for dbo.Computer table
ALTER TABLE dbo.[Computer]
ADD  CONSTRAINT [PK_Computer] PRIMARY KEY CLUSTERED (ComputerId ASC)
GO

ALTER TABLE [dbo].[Computer] ADD  CONSTRAINT DF_Computer_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].[Computer] ADD  CONSTRAINT DF_Computer_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Computer table
ALTER TABLE [PcType]
ADD  CONSTRAINT PK_PcType_PcTypeId PRIMARY KEY CLUSTERED (PcTypeId ASC)
GO

ALTER TABLE [dbo].[PcType] ADD  CONSTRAINT [DF_PcType_CreatedAt]  DEFAULT (getdate()) FOR [CreateAT]
GO

ALTER TABLE [dbo].[PcType] ADD  CONSTRAINT [DF_PcType_UpdatedAt]  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Model table
ALTER TABLE dbo.[Model]
ADD  CONSTRAINT PK_Model_ModelId PRIMARY KEY CLUSTERED (ModelId ASC)

ALTER TABLE [dbo].[Model] ADD  CONSTRAINT [DF_Model_CreatedAt]  DEFAULT (getdate()) FOR [CreatedAt]
GO

ALTER TABLE [dbo].[Model] ADD  CONSTRAINT [DF_Model_UpdatedAt]  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Area table
ALTER TABLE dbo.[Area]
ADD  CONSTRAINT PK_Area PRIMARY KEY CLUSTERED (AreaId ASC)

ALTER TABLE [dbo].Area ADD  CONSTRAINT DF_Area_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].Area ADD  CONSTRAINT DF_Area_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO
-- Constraints for dbo.OU table
ALTER TABLE dbo.[OU]
ADD  CONSTRAINT PK_OU PRIMARY KEY CLUSTERED (OUId ASC)

ALTER TABLE [dbo].OU ADD  CONSTRAINT DF_OU_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].OU ADD  CONSTRAINT DF_OU_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Plant table
ALTER TABLE [Plant]
ADD  CONSTRAINT PK_Plant PRIMARY KEY CLUSTERED (PlantId ASC)

ALTER TABLE [dbo].[Plant] ADD  CONSTRAINT DF_Plant_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Plant] ADD  CONSTRAINT DF_Plant_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Node table
ALTER TABLE [Node]
ADD  CONSTRAINT PK_Node PRIMARY KEY CLUSTERED (NodeId ASC)

ALTER TABLE [dbo].[Node] ADD  CONSTRAINT DF_Node_CreateAT  DEFAULT (getdate()) FOR [CreateAT]
GO
ALTER TABLE [dbo].[Node] ADD  CONSTRAINT DF_Node_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO
-- Constraints for dbo.Port table
ALTER TABLE [Port]
ADD  CONSTRAINT PK_Port PRIMARY KEY CLUSTERED (PortId ASC)

ALTER TABLE [dbo].[Port] ADD  CONSTRAINT DF_Port_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Port] ADD  CONSTRAINT DF_Port_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

--ALTER TABLE [dbo].[Port]  
--WITH CHECK ADD CONSTRAINT [FK_Port_Node] FOREIGN KEY([NodeId])
--REFERENCES [dbo].[Node] ([NodeId])
--GO

--ALTER TABLE [dbo].[Port] CHECK CONSTRAINT [FK_Port_Node]
--GO

-- Constraints for dbo.PadLock table
ALTER TABLE [PadLock]
ADD  CONSTRAINT PK_PadLock PRIMARY KEY CLUSTERED (PadLockId ASC)

ALTER TABLE [dbo].[PadLock] ADD  CONSTRAINT DF_PadLock_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PadLock] ADD  CONSTRAINT DF_PadLock_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO
--ALTER TABLE [dbo].[PadLock] DROP CONSTRAINT [FK_PadLock_Idf]
--GO

ALTER TABLE [dbo].[PadLock]  
WITH CHECK ADD CONSTRAINT [FK_PadLock_Idf] FOREIGN KEY([IdfName])
REFERENCES [dbo].[Idf] ([IdfName])

ALTER TABLE [dbo].[PadLock] CHECK CONSTRAINT [FK_PadLock_Idf]
GO

-- Constraints for dbo.Idf table
ALTER TABLE [Idf]
ADD  CONSTRAINT PK_Idf PRIMARY KEY CLUSTERED (IdfName ASC)

ALTER TABLE [dbo].[Idf] ADD  CONSTRAINT DF_Idf_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO

ALTER TABLE [dbo].[Idf] ADD  CONSTRAINT DF_Idf_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Vlan table
ALTER TABLE [Vlan]
ADD  CONSTRAINT PK_Vlan PRIMARY KEY CLUSTERED (AssetId ASC)

ALTER TABLE [dbo].[Vlan] ADD  CONSTRAINT DF_Vlan_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].[Vlan] ADD  CONSTRAINT DF_Vlan_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO
ALTER TABLE [dbo].[Vlan] ADD  CONSTRAINT UQ_Vlan_VlanName  unique (VlanName)
GO

-- Constraints for dbo.Switch table
ALTER TABLE [Switch]
ADD  CONSTRAINT PK_Switch PRIMARY KEY CLUSTERED (SwitchId ASC)

ALTER TABLE [dbo].[Switch] ADD  CONSTRAINT DF_Switch_CreateAT  DEFAULT (getdate()) FOR [CreateAT]
GO
ALTER TABLE [dbo].[Switch] ADD  CONSTRAINT DF_Switch_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO
-- Constraints for dbo.Switch table reference [Idf]
ALTER TABLE [dbo].[Switch]  
WITH CHECK ADD CONSTRAINT [FK_Switch_Idf] FOREIGN KEY([IdfName])
REFERENCES [dbo].[Idf] ([IdfName])

ALTER TABLE [dbo].[Switch] CHECK CONSTRAINT [FK_Switch_IdfName]
GO
-- Constraints for dbo.Switch table reference [Vlan]
ALTER TABLE [dbo].[Switch]  
WITH CHECK ADD CONSTRAINT [FK_Switch_Vlan] FOREIGN KEY([VlanName])
REFERENCES [dbo].[Vlan] ([VlanName])

ALTER TABLE [dbo].[Switch] CHECK CONSTRAINT [FK_Switch_Vlan]
GO
-- Constraints for dbo.Switch table reference [PcType]
ALTER TABLE [dbo].[Switch]  
WITH CHECK ADD CONSTRAINT [FK_Switch_PcType] FOREIGN KEY([PcTypeId])
REFERENCES [dbo].[PcType] ([PcTypeId])

ALTER TABLE [dbo].[Switch] CHECK CONSTRAINT [FK_Switch_PcType]
GO

-- Constraints for dbo.UPS table
ALTER TABLE [Ups]
ADD  CONSTRAINT PK_Ups PRIMARY KEY CLUSTERED (UpsId ASC)

ALTER TABLE [dbo].[Ups] ADD  CONSTRAINT DF_Ups_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO

ALTER TABLE [dbo].[Ups] ADD  CONSTRAINT DF_Ups_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Scanner table
ALTER TABLE [Scanner]
ADD  CONSTRAINT PK_Scanner PRIMARY KEY CLUSTERED (ScannerId ASC)

ALTER TABLE [dbo].[Scanner] ADD  CONSTRAINT DF_Scanner_CreatedAt  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Scanner] ADD  CONSTRAINT DF_Scanner_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.Cctv table
ALTER TABLE [Cctv]
ADD  CONSTRAINT [PK_Cctv] PRIMARY KEY CLUSTERED (AssetId ASC)
GO

ALTER TABLE [dbo].[Cctv] ADD  CONSTRAINT DF_Cctv_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].[Cctv] ADD  CONSTRAINT DF_Cctv_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.AccessPoint table
ALTER TABLE AccessPoint
ADD  CONSTRAINT [PK_AccessPoint] PRIMARY KEY CLUSTERED (AssetId ASC)
GO

ALTER TABLE [dbo].AccessPoint ADD  CONSTRAINT DF_AccessPoint_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].AccessPoint ADD  CONSTRAINT DF_AccessPoint_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.HandHeld table
ALTER TABLE HandHeld
ADD  CONSTRAINT [PK_HandHeld] PRIMARY KEY CLUSTERED (AssetId ASC)
GO

ALTER TABLE [dbo].HandHeld ADD  CONSTRAINT DF_HandHeld_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO

ALTER TABLE [dbo].HandHeld ADD  CONSTRAINT DF_HandHeld_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO


-- Constraints for dbo.OtherDevice table
ALTER TABLE OtherDevice
ADD  CONSTRAINT PK_OtherDevice PRIMARY KEY CLUSTERED (AssetId ASC)

ALTER TABLE [dbo].OtherDevice ADD  CONSTRAINT DF_OtherDevice_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].OtherDevice ADD  CONSTRAINT DF_OtherDevice_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.OtherDevice table
ALTER TABLE OTDevice
ADD  CONSTRAINT PK_OTDevice PRIMARY KEY CLUSTERED (AssetId ASC)

ALTER TABLE [dbo].OTDevice ADD  CONSTRAINT DF_OTDevice_CreatedAt  DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].OTDevice ADD  CONSTRAINT DF_OTDevice_UpdatedAt  DEFAULT (getdate()) FOR UpdatedAt
GO

-- Constraints for dbo.ServiceAccount table
ALTER TABLE [dbo].[ServiceAccount] ADD  CONSTRAINT PK_ServiceAccount PRIMARY KEY CLUSTERED (AssetId ASC)
GO
ALTER TABLE [dbo].[ServiceAccount] ADD  CONSTRAINT DF_ServiceAccount_CreatedAt DEFAULT (getdate()) FOR CreatedAt
GO
ALTER TABLE [dbo].[ServiceAccount] ADD  CONSTRAINT DF_ServiceAccount_UpdatedAt DEFAULT (getdate()) FOR UpdatedAt
GO



ALTER TABLE dbo.Asset
    ADD CONSTRAINT UQ_Asset UNIQUE (AssetId);
GO