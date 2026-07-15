' Static Model


Public Class clsInvoiceDetail

  Private mstrStateDescription As String
  Private mintStateId As Integer
  Private mstrFareWithOutTaxes As String
  Private mstrFareWithTaxes As String
  Private mintProductId As Integer
  Private mstrTicketNumber As String
  Private mstrConfirmationNumber As String
  Private mstrSerieNumber As String

	Public Property SerieNumber As String
		Get
      Return mstrSerieNumber
		End Get
		Set(Byval Value as String)
      mstrSerieNumber = Value
		End Set  
	End Property
  Public Property TicketNumber() As String
    Get
      Return mstrTicketNumber
    End Get
    Set(ByVal Value As String)
      mstrTicketNumber = Value
    End Set
  End Property
  Public Property ConfirmationNumber() As String
    Get
      Return mstrConfirmationNumber
    End Get
    Set(ByVal Value As String)
      mstrConfirmationNumber = Value
    End Set
  End Property
  Public Property ProductId() As Integer
    Get
      Return mintProductId
    End Get
    Set(ByVal Value As Integer)
      mintProductId = Value
    End Set
  End Property
  Public Property FareWithTaxes() As String
    Get
      Return mstrFareWithTaxes
    End Get
    Set(ByVal Value As String)
      mstrFareWithTaxes = Value
    End Set
  End Property
  Public Property FareWithOutTaxes() As String
    Get
      Return mstrFareWithOutTaxes
    End Get
    Set(ByVal Value As String)
      mstrFareWithOutTaxes = Value
    End Set
  End Property
  Public SupplierId As Integer
  Public Property StateId() As Integer
    Get
      Return mintStateId
    End Get
    Set(ByVal Value As Integer)
      mintStateId = Value
    End Set
  End Property
  Public Property StateDescription() As String
    Get
      Return mstrStateDescription
    End Get
    Set(ByVal Value As String)
      mstrStateDescription = Value
    End Set
  End Property
End Class ' END CLASS DEFINITION clsInvoiceDetail
