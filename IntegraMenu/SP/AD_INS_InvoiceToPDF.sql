CREATE PROCEDURE AD_INS_InvoiceToPDF(@InvoiceID int)
AS
BEGIN

DECLARE @GDSFileid int

--Select @GDSFileid = GD.id 
--from [file] F
--inner join GDSFile GD on GD.FileID=F.id
--inner join FileDetails FD on FD.FileId =F.id
--inner join InvoiceDetails ID on ID.FileDetailId=FD.id
--inner join Invoice I on I.id=ID.InvoiceId
--where I.id=@InvoiceID

INSERT INTO [dbo].[InvoiceToPDF]
           ([InvoiceID]
           ,[GDSFileid]
           ,[StateID]
           ,[Description])
     VALUES
           (@InvoiceID,0,0,'')
		   
		   END