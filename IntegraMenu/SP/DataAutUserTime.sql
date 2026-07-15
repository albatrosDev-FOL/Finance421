INSERT INTO [dbo].[Aut_User_Times]
           ([UserId]
           ,[IsFirstTime]
           ,[LastChangeDate]
           ,[LastAccessDate]
           ,[IsLocked]
           ,[LockDate]
           ,[PwdOld1]
           ,[PwdOld2]
           ,[PwdOld3]
           ,[Question1]
           ,[Question2]
           ,[Question3]
           ,[Answer1]
           ,[Answer2]
           ,[Answer3])(
     SELECT CodeUser,1,GETDATE(),GETDATE(),0,'','','','','','','','','','' FROM Aut_User) 



