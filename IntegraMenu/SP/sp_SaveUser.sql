CREATE PROCEDURE [dbo].[sp_SaveUser] (@intCodeUser Int,
					@strFirstName VarChar(30),
					@strLastName VarChar(30),
					@strDocumentNumber VarChar(15),
					@intDocumentTypeID Int,
					@strLogin VarChar(40),
					@strPassword VarChar(384),
					@Activo BIT,
					@Bloqueado BIT,
					@intMaxID Int OutPut,
					@intTransaction Int OutPut) AS

BEGIN
If @intCodeUser > 0
 Begin
   Execute sp_UpdateUser @intCodeUser,@strFirstName,@strLastName,@strDocumentNumber,@intDocumentTypeID,@strLogin,@strPassword, @Activo, @Bloqueado

   Set @intTransaction = 1
   Set @intMaxID = @intCodeUser
 End
Else
 Begin 
   Execute sp_InsertUser @strFirstName,@strLastName,@strDocumentNumber,@intDocumentTypeID,@strLogin,@strPassword, @Activo

   Set @intTransaction = 2
   Select @intMaxID = Max(CodeUser) From Aut_User
 End
END

