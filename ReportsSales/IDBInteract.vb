Public Interface IDbInteract
  Property UdlFileName() As String
  Property DBError() As String
  Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
  Sub LoadProperties(ByVal oRow As DataRow)
End Interface


