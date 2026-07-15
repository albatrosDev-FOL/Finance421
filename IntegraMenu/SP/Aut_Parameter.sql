INSERT INTO Aut_Parameter
           (ParamCode
           ,ParName
           ,ParValue)
     VALUES
           (1001
           ,'Inactive'
           ,convert(varchar,GETDATE()));
		   
INSERT INTO Aut_Parameter
           (ParamCode
           ,ParName
           ,ParValue)
     VALUES
           (1002
           ,'Days to inactivate user'
           ,30);
		   
INSERT INTO Aut_Parameter
           (ParamCode
           ,ParName
           ,ParValue)
     VALUES
           (1003
           ,'Days to change password'
           ,30);



