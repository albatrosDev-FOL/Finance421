Imports BackOffice.Backoffice
Namespace Treasury_IO
    Public Class TreasuryClassRC
        Private mDateRc As DateTime
        Private mAccount As String
        Public Property DateRc() As DateTime
            Get
                Return mDateRc
            End Get
            Set(ByVal Value As DateTime)
                mDateRc = Value
            End Set
        End Property
        Public Property Account() As String
            Get
                Return mAccount
            End Get
            Set(ByVal Value As String)
                mAccount = Value
            End Set
        End Property
    End Class

End Namespace
