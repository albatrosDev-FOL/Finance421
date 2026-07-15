Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class FrmBuscaEmployee
        Inherits IntegraMenuUserC.IntegraForm

        Public dsEmployees As DataSet
        Public SearchOk As Boolean
        Public mintSupplierID As Integer
        Public tipobusqueda As Integer
        Public mintThirdID As Integer
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objParameters As Collection


#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'Form overrides dispose to clean up the component list.
        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents rdNumber As System.Windows.Forms.RadioButton
        Friend WithEvents rdTen As System.Windows.Forms.RadioButton
        Friend WithEvents txtN As System.Windows.Forms.TextBox
        Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents btnSearch As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblSupplierName As IntegraMenuUserC.uscLabel

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblSupplierName = New IntegraMenuUserC.uscLabel()
            Me.rdNumber = New System.Windows.Forms.RadioButton()
            Me.rdTen = New System.Windows.Forms.RadioButton()
            Me.txtN = New System.Windows.Forms.TextBox()
            Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnSearch = New IntegraMenuUserC.uscIntegraBoton()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.lblSupplierName)
            Me.GroupBox1.Controls.Add(Me.rdNumber)
            Me.GroupBox1.Controls.Add(Me.rdTen)
            Me.GroupBox1.Controls.Add(Me.txtN)
            Me.GroupBox1.Location = New System.Drawing.Point(2, 0)
            Me.GroupBox1.Margin = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Padding = New System.Windows.Forms.Padding(2)
            Me.GroupBox1.Size = New System.Drawing.Size(432, 116)
            Me.GroupBox1.TabIndex = 1
            Me.GroupBox1.TabStop = False
            '
            'lblSupplierName
            '
            Me.lblSupplierName.AutoSize = True
            Me.lblSupplierName.Location = New System.Drawing.Point(13, 128)
            Me.lblSupplierName.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
            Me.lblSupplierName.Name = "lblSupplierName"
            Me.lblSupplierName.Size = New System.Drawing.Size(0, 13)
            Me.lblSupplierName.TabIndex = 21
            Me.lblSupplierName.Visible = False
            '
            'rdNumber
            '
            Me.rdNumber.Location = New System.Drawing.Point(16, 50)
            Me.rdNumber.Margin = New System.Windows.Forms.Padding(2)
            Me.rdNumber.Name = "rdNumber"
            Me.rdNumber.Size = New System.Drawing.Size(143, 23)
            Me.rdNumber.TabIndex = 5
            Me.rdNumber.Text = "Numero de documento"
            '
            'rdTen
            '
            Me.rdTen.Checked = True
            Me.rdTen.Location = New System.Drawing.Point(14, 11)
            Me.rdTen.Margin = New System.Windows.Forms.Padding(2)
            Me.rdTen.Name = "rdTen"
            Me.rdTen.Size = New System.Drawing.Size(145, 23)
            Me.rdTen.TabIndex = 3
            Me.rdTen.TabStop = True
            Me.rdTen.Text = "Todos"
            '
            'txtN
            '
            Me.txtN.Location = New System.Drawing.Point(171, 53)
            Me.txtN.Margin = New System.Windows.Forms.Padding(2)
            Me.txtN.Name = "txtN"
            Me.txtN.Size = New System.Drawing.Size(140, 20)
            Me.txtN.TabIndex = 7
            Me.txtN.Visible = False
            '
            'btnCancel
            '
            Me.btnCancel.Location = New System.Drawing.Point(360, 128)
            Me.btnCancel.Margin = New System.Windows.Forms.Padding(2)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(68, 22)
            Me.btnCancel.TabIndex = 4
            Me.btnCancel.Text = "Cancelar"
            '
            'btnSearch
            '
            Me.btnSearch.Location = New System.Drawing.Point(287, 128)
            Me.btnSearch.Margin = New System.Windows.Forms.Padding(2)
            Me.btnSearch.Name = "btnSearch"
            Me.btnSearch.Size = New System.Drawing.Size(68, 22)
            Me.btnSearch.TabIndex = 3
            Me.btnSearch.Text = "Aceptar"
            '
            'FrmBuscaEmployee
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.ClientSize = New System.Drawing.Size(442, 156)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnSearch)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Margin = New System.Windows.Forms.Padding(2)
            Me.Name = "FrmBuscaEmployee"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Buscar"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click

            Dim objEmployee As New Transactions.clsTransactionPayroll
            objEmployee.UdlFileName = gstrBackOfficeUDLName
            objEmployee.TravelAgencyID = gintTravelAgencyBranchID

            If Me.rdTen.Checked Then

                objEmployee.Busqueda = 1


            ElseIf Me.rdNumber.Checked Then

                objEmployee.Busqueda = 3
                objEmployee.DocumentNumber = Me.txtN.Text

            End If

            Try

                If (Me.tipobusqueda = 1) Then
                    objEmployee.SearchEmployees()
                    dsEmployees = objEmployee.Employees
                ElseIf (Me.tipobusqueda = 2) Then
                    objEmployee.SearchNominaEmpleados()
                    dsEmployees = objEmployee.NominaEmpleados
                End If


                Me.SearchOk = True
                Me.Close()

            Catch ex As Exception

                MsgBox("Error " & ex.Message)

            End Try

        End Sub

        Private Sub rdNumber_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdNumber.CheckedChanged

            If Me.rdNumber.Checked Then
                Me.txtN.Visible = True
            Else
                Me.txtN.Visible = False
            End If

        End Sub

        Private Sub btnCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub
        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)

            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)

        End Function

        Private Sub getSupplier()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "sp_GetSupplierCXP"
            objParameters = New Collection
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            AddParameter("@intId", DbType.Int32, mintThirdID, ParameterDirection.Input)
            AddParameter("@intSupplier", DbType.Int32, 0, ParameterDirection.InputOutput)

            If objDatabase.ExecuteSP(objParameters) Then

                mintSupplierID = objParameters.Item(2).Value

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

        End Sub


        Private Sub txtSupplierCode_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

            Dim dsclient As DataSet
            mobjThridParty = New ThirdParties.clsThirdParties
            mobjThridParty.UdlFileName = gstrBackOfficeUDLName

            'mobjThridParty.ThirdPartyTypeID = 0
            mobjThridParty.FirstName = "%"
            mobjThridParty.LastName = "%"
            mobjThridParty.TravelAgencyBranchID = gintTravelAgencyBranchID

            dsclient = mobjThridParty.List()

            If dsclient.Tables(0).Rows.Count = 0 Then   ' no existe el nit

                'MsgBox("No existe el tercero")
                Dim oo As Object
                Dim ii As System.EventArgs
                cmdSearch_Click(oo, ii)

            Else

                Me.lblSupplierName.Text = IIf(dsclient.Tables(0).Rows(0).Item("DocumentTypeId") <> 4, dsclient.Tables(0).Rows(0).Item("LastName") & " " &
                            dsclient.Tables(0).Rows(0).Item("FirstName"), dsclient.Tables(0).Rows(0).Item("FirstName"))
                mintThirdID = dsclient.Tables(0).Rows(0).Item("ID")
                getSupplier()

            End If

            dsclient = Nothing
            mobjThridParty = Nothing




        End Sub

        Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            mobjThridParty = New ThirdParties.clsThirdParties


            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty
            objfrmSearchT.ThirdPartyTypeID = 0
            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then
                Me.lblSupplierName.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " & mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID
                getSupplier()
            Else
                MsgBox("Debe seleccionar un tercero")
            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub

        Private Sub chkPendiente_CheckedChanged(sender As Object, e As EventArgs)

        End Sub
    End Class


End Namespace










