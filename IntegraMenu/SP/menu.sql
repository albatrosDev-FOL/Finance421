
INSERT INTO [dbo].[Aut_OptionMenu]
           ([CodeOpM]
           ,[Name]
           ,[Alias]
           ,[CodeSubm])
     VALUES
           (350,
			'Ventas',
           'mnuVentas',
           1)


INSERT INTO [dbo].[Aut_OptionMenu]
           ([CodeOpM]
           ,[Name]
           ,[Alias]
           ,[CodeSubm])
     VALUES
           (323,
			'Carga Terceros Saldos',
           'mnuCargaTercerosSaldos',
           1)

INSERT INTO [dbo].[Aut_OptionMenu]
           ([CodeOpM]
           ,[Name]
           ,[Alias]
           ,[CodeSubm])
     VALUES
           (322,
			'Documentos',
           'mnuDocuments',
           1)

INSERT INTO [dbo].[Aut_OptionMenu]
           ([CodeOpM]
           ,[Name]
           ,[Alias]
           ,[CodeSubm])
     VALUES
           (321,
			'Tiquetes',
           'mnuTicket',
           1)

INSERT INTO [dbo].[Aut_OptionMenu]
           ([CodeOpM]
           ,[Name]
           ,[Alias]
           ,[CodeSubm])
     VALUES
           (320,
			'Catalogos',
           'mnuCatalogos',
           1)
		   
IF NOT EXISTS(SELECT * FROM Aut_OptionMPermission_Role Where CodeRole=1 And CodeOpM=350)
INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])VALUES(1,350)

IF NOT EXISTS(SELECT * FROM Aut_OptionMPermission_Role Where CodeRole=1 And CodeOpM=323)
INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])VALUES(1,323)

IF NOT EXISTS(SELECT * FROM Aut_OptionMPermission_Role Where CodeRole=1 And CodeOpM=322)
INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])VALUES(1,322)

IF NOT EXISTS(SELECT * FROM Aut_OptionMPermission_Role Where CodeRole=1 And CodeOpM=321)
INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])VALUES(1,321)

IF NOT EXISTS(SELECT * FROM Aut_OptionMPermission_Role Where CodeRole=1 And CodeOpM=320)
INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])VALUES(1,320)







		   
		   
		   
		   