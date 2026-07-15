Public Class ProgressLoad
    Dim frm As New FileParser.Progress_
    Public Function Show()
        frm.Show()
    End Function
    Public Function Close()
        frm.Close()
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
    Public Function MinitValue(ByVal Init As Integer)
        frm.ProgressBar1.Minimum = Init
    End Function

    Public Function MaxValue(ByVal Init As Integer)
        frm.ProgressBar1.Maximum = Init
    End Function

    Public Function SetStep()
        frm.ProgressBar1.PerformStep()
        'frm.ProgressBar1.Value = frm.ProgressBar1.Value + 1
    End Function
    Public Function Refresh()
        Me.Refresh()
    End Function
    Public Function Flush()
        frm.ProgressBar1.Refresh()
        frm.Refresh()
    End Function

End Class
