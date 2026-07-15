CREATE PROC CrearDataqualityMenus
AS
BEGIN
	DECLARE @IdMaxMenu INT
	IF NOT EXISTS (SELECT * FROM [Aut_OptionMenu] WHERE Name IN ('Base de Datos','Limpieza Base de Datos','Consulta Historico'))
	BEGIN
		--INSERTA [Aut_OptionMenu]
		SET @IdMaxMenu = (SELECT MAX(CodeOpM) FROM [Aut_OptionMenu])
		INSERT INTO [dbo].[Aut_OptionMenu]([CodeOpM],[Name],[Alias],[CodeSubm])
		VALUES		(@IdMaxMenu+1,'Base de Datos','mnuBaseDatos',1)
		INSERT INTO [dbo].[Aut_OptionMenu]([CodeOpM],[Name],[Alias],[CodeSubm])
		VALUES		(@IdMaxMenu+2,'Limpieza Base de Datos','mnuLimpieza',1)
		INSERT INTO [dbo].[Aut_OptionMenu]([CodeOpM],[Name],[Alias],[CodeSubm])
		VALUES		(@IdMaxMenu+3,'Consulta Historico','ConsultaHistorico',1)

		--INSERTA [Aut_Jerarquia]
		INSERT INTO [dbo].[Aut_Jerarquia]([Code],[CodeG])
		VALUES		(@IdMaxMenu+1,1)
		INSERT INTO [dbo].[Aut_Jerarquia]([Code],[CodeG])
		VALUES		(@IdMaxMenu+2,@IdMaxMenu+1)
		INSERT INTO [dbo].[Aut_Jerarquia]([Code],[CodeG])
		VALUES		(@IdMaxMenu+3,1)

		--INSERTA Aut_OptionMPermission_Role
		INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])
		VALUES		(1,@IdMaxMenu+1)
		INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])
		VALUES		(1,@IdMaxMenu+2)
		INSERT INTO [dbo].[Aut_OptionMPermission_Role]([CodeRole],[CodeOpM])
		VALUES		(1,@IdMaxMenu+3)
	END
	ELSE
	BEGIN
		PRINT 'MENUS DATA QUALITY YA CREADOS'
	END
END

