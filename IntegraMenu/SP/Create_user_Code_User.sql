IF NOT EXISTS (SELECT CodeUser FROM [Autenticacion].[dbo].Aut_User usu WHERE UPPER(usu.Login) = 'ROBOT_USER')
	BEGIN 
		DECLARE @INTUSERID INT
		
		INSERT INTO [Autenticacion].[dbo].[Aut_User]([CodeUser],[Login],[Password],[FirstName],[LastName],[IdNumber],[IdType],[Activo])
		VALUES	((SELECT MAX([CodeUser])+1 FROM [Autenticacion].[dbo].[Aut_User]),'ROBOT_USER','961458813866117086917753825747451876094734356833563',
						'Robot','User','1111111111',1,1)
		
		Select @INTUSERID=Max(CodeUser) From [Aut_User]

		select @INTUSERID
		Select CodeTAB into #TempA from Aut_TABranches

		INSERT INTO [dbo].[Aut_UserTravelAgencyBranch]
          SELECT @INTUSERID,CodeTAB from #TempA

		 IF NOT EXISTS (SELECT * FROM [Autenticacion].[dbo].Aut_Role usu WHERE usu.CodeRole = 99999)
		 BEGIN
		 INSERT INTO [dbo].[Aut_Role]
           ([CodeRole]
           ,[Name]
           ,[Description]
           ,[CodeApp])
		VALUES
           (99999,'Ventas online', 'Robot Documentador Ventas Online',1)

		Insert INTO [dbo].[Aut_OptionMPermission_Role]VALUES(99999,36)

		Insert INTO [dbo].[Aut_User_Role]VALUES(99999,@INTUSERID)
		END
		DROP TABLE #TempA
	END
	ELSE
	BEGIN
		select @INTUSERID=CodeUser From [Aut_User]usu where  UPPER(usu.Login) = 'ROBOT_USER'
				
		Select CodeTAB into #TempA1 from Aut_TABranches

		INSERT INTO [dbo].[Aut_UserTravelAgencyBranch]
          SELECT @INTUSERID,CodeTAB from #TempA1

 IF NOT EXISTS (SELECT * FROM [Autenticacion].[dbo].Aut_Role usu WHERE usu.CodeRole = 99999)
		 BEGIN
		INSERT INTO [dbo].[Aut_Role]
           ([CodeRole]
           ,[Name]
           ,[Description]
           ,[CodeApp])
		VALUES
           (99999,'Ventas online', 'Robot Documentador Ventas Online',1)

		Insert INTO [dbo].[Aut_OptionMPermission_Role]VALUES(99999,36)

		Insert INTO [dbo].[Aut_User_Role]VALUES(99999,@INTUSERID)
		end
		DROP TABLE #TempA1
	END

