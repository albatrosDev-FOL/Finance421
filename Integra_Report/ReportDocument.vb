'Clase que hereda de Reportdocument para especializarla y corregir el paso de parametros
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions
Imports CrystalDecisions.CrystalReports
Imports CrystalDecisions.Shared
Namespace Integra_report
    Public Class ReportDocument
        Inherits CrystalDecisions.CrystalReports.Engine.ReportDocument
        Private paramFields As New CrystalDecisions.Shared.ParameterFields
        Public Overrides ReadOnly Property ParameterFields As CrystalDecisions.Shared.ParameterFields
            Get
                Return paramFields
            End Get
        End Property
        Public Overrides Sub Load(filename As String)
            MyBase.Load(filename)
        End Sub
        'Public Overloads Function OpenSubreport(ByVal subreportname As String) As Integra_report.ReportDocument
        '    Return CType(MyBase.OpenSubreport(subreportname), Integra_report.ReportDocument)
        'End Function
        Public Overrides Function OpenSubreport(ByVal subreportname As String) As CrystalDecisions.CrystalReports.Engine.ReportDocument
            Return MyBase.OpenSubreport(subreportname)
        End Function

        Public Overrides Sub SetParameterValue(name As String, val As Object)
            Dim paramField As New CrystalDecisions.Shared.ParameterField
            Dim paramDiscreteValue As New CrystalDecisions.Shared.ParameterDiscreteValue
            paramField.Name = name
            paramDiscreteValue.Value = val
            paramField.CurrentValues.Add(paramDiscreteValue)
            paramFields.Add(paramField)
        End Sub
       

        Public Overloads Sub ExportReport()

        End Sub
    End Class
End Namespace
