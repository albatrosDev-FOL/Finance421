
Public Class FormProperties
    Private mstrUdlFile As String
    Dim frm As New FileParser.Frm_FileConfiguration

    Public Function Show()
        frm.UdlFile = mstrUdlFile
        frm.ShowDialog()
    End Function
    Private objParent As Object
    Public Property MdiParent() As Object
        Get
            Return objParent
        End Get
        Set(ByVal Value As Object)
            objParent = Value
        End Set
    End Property
    Public Property UdlFileName() As String
        Get
            Return mstrUdlFile
        End Get
        Set(ByVal Value As String)
            mstrUdlFile = Value
        End Set
    End Property
    Public Property GetBank() As String
        Get
            Return frm.FinancialGroup.Text
        End Get
        Set(ByVal Value As String)
            frm.FinancialGroup.SelectedValue = Value
        End Set
    End Property

    Public Property GetDataSet() As DataSet
        Get
            Return frm.Data_set
        End Get
        Set(ByVal Value As DataSet)
            frm.Data_set = Value
        End Set
    End Property
End Class
