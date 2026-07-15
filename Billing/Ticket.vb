' Static Model


Public Class Ticket

	
	Private m___StockID as Integer
	Public Property StockID As Integer
		Get
			return m___StockID 	
		End Get
		Set(Byval Value as Integer)
			m___StockID=Value
		End Set  
	End Property
	
	Private m___SerieNumber as Integer
	Public Property SerieNumber As Integer
		Get
			return m___SerieNumber 	
		End Get
		Set(Byval Value as Integer)
			m___SerieNumber=Value
		End Set  
	End Property
	
	Private m___TicketNumber as String
	Public Property TicketNumber As String
		Get
			return m___TicketNumber 	
		End Get
		Set(Byval Value as String)
			m___TicketNumber=Value
		End Set  
	End Property
	
	Private m___DetailId as Integer
	Public Property DetailId As Integer
		Get
			return m___DetailId 	
		End Get
		Set(Byval Value as Integer)
			m___DetailId=Value
		End Set  
	End Property
	
	Private m___Value as Decimal
	Public Property Value As Decimal
		Get
			return m___Value 	
		End Get
		Set(Byval Value as Decimal)
			m___Value=Value
		End Set  
	End Property
	
	Private m___SupplierId as Integer
	Public Property SupplierId As Integer
		Get
			return m___SupplierId 	
		End Get
		Set(Byval Value as Integer)
			m___SupplierId=Value
		End Set  
	End Property
	' Anular tiquete
	' cambia el estado de los detalles de  la factura, crea nota credito  con concepto de anulacion, actualiza stock de tiquetes (anulado), actualiza cartera
	' 
	' sp_upd_invoiceDetailState
	' sp_ins_CreditNote
	' sp_upd_Stock
	' sp_ins_movement*()
	' sp_upd_balance*()
	' 
	
	Public Function Cancel () As Boolean
		
	End Function

	' Reembolso
	' Cambia el estado de los detalles de  la factura, crea nota credito  con concepto de reembolso, actualiza stock de tiquetes (Reembolsado), actualiza cartera
	' 
	' sp_upd_invoiceDetailState
	' sp_ins_CreditNote
	' sp_upd_Stock
	' sp_ins_movement*
	' sp_upd_balance*
	' 
	
	Public Function Repay () As Boolean
		
	End Function

End Class ' END CLASS DEFINITION Ticket
