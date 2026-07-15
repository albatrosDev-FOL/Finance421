Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Accounting
    Public Class FrmChangeThirdPay
        Inherits IntegraMenuUserC.IntegraForm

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
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cmdFindThird As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtThirdParty As System.Windows.Forms.TextBox
        Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Button2 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblThird As System.Windows.Forms.Label
        Friend WithEvents Button3 As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Button3 = New IntegraMenuUserC.uscIntegraBoton()
            Me.TextBox1 = New System.Windows.Forms.TextBox()
            Me.lblThird = New IntegraMenuUserC.uscLabel()
            Me.Button2 = New IntegraMenuUserC.uscIntegraBoton()
            Me.Button1 = New IntegraMenuUserC.uscIntegraBoton()
            Me.cmdFindThird = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtThirdParty = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.SuspendLayout()
            '
            'Label1
            '
            Me.Label1.Location = New System.Drawing.Point(19, 18)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(154, 19)
            Me.Label1.TabIndex = 0
            Me.Label1.Text = "Cambiar"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.Label3)
            Me.GroupBox1.Controls.Add(Me.Button3)
            Me.GroupBox1.Controls.Add(Me.TextBox1)
            Me.GroupBox1.Controls.Add(Me.lblThird)
            Me.GroupBox1.Controls.Add(Me.Button2)
            Me.GroupBox1.Controls.Add(Me.Button1)
            Me.GroupBox1.Controls.Add(Me.cmdFindThird)
            Me.GroupBox1.Controls.Add(Me.txtThirdParty)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Location = New System.Drawing.Point(4, -1)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(388, 205)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(29, 166)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(0, 17)
            Me.Label3.TabIndex = 19
            '
            'Button3
            '
            Me.Button3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Button3.Location = New System.Drawing.Point(340, 126)
            Me.Button3.Name = "Button3"
            Me.Button3.Size = New System.Drawing.Size(37, 26)
            Me.Button3.TabIndex = 18
            Me.Button3.Text = "..."
            '
            'TextBox1
            '
            Me.TextBox1.Location = New System.Drawing.Point(19, 129)
            Me.TextBox1.Name = "TextBox1"
            Me.TextBox1.Size = New System.Drawing.Size(313, 22)
            Me.TextBox1.TabIndex = 17
            '
            'lblThird
            '
            Me.lblThird.AutoSize = True
            Me.lblThird.Location = New System.Drawing.Point(29, 74)
            Me.lblThird.Name = "lblThird"
            Me.lblThird.Size = New System.Drawing.Size(0, 17)
            Me.lblThird.TabIndex = 16
            '
            'Button2
            '
            Me.Button2.Location = New System.Drawing.Point(184, 172)
            Me.Button2.Name = "Button2"
            Me.Button2.Size = New System.Drawing.Size(90, 26)
            Me.Button2.TabIndex = 14
            Me.Button2.Text = "Aceptar"
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(281, 172)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(96, 26)
            Me.Button1.TabIndex = 13
            Me.Button1.Text = "Cancelar"
            '
            'cmdFindThird
            '
            Me.cmdFindThird.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdFindThird.Location = New System.Drawing.Point(343, 33)
            Me.cmdFindThird.Name = "cmdFindThird"
            Me.cmdFindThird.Size = New System.Drawing.Size(34, 27)
            Me.cmdFindThird.TabIndex = 12
            Me.cmdFindThird.Text = "..."
            '
            'txtThirdParty
            '
            Me.txtThirdParty.Location = New System.Drawing.Point(23, 37)
            Me.txtThirdParty.Name = "txtThirdParty"
            Me.txtThirdParty.Size = New System.Drawing.Size(313, 22)
            Me.txtThirdParty.TabIndex = 11
            '
            'Label2
            '
            Me.Label2.Location = New System.Drawing.Point(19, 102)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(39, 18)
            Me.Label2.TabIndex = 1
            Me.Label2.Text = "Por"
            '
            'FrmChangeThird
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(416, 230)
            Me.Controls.Add(Me.GroupBox1)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "FrmChangeThird"
            Me.Text = "Reasignar tercero"
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdID As Integer
        'Private mobjThridParty As ThirdParties.clsThirdParties
        Private mintThirdIDNew As Integer
        Dim oparams As Collection

        Private Sub cmdFindThird_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdFindThird.Click
            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.txtThirdParty.Text = mobjThridParty.DocumentNumber
                Me.lblThird.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdID = mobjThridParty.ID

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing
        End Sub


        Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
            mobjThridParty = New ThirdParties.clsThirdParties

            Dim objfrmSearchT As frmCustomerSearchc
            objfrmSearchT = New frmCustomerSearchc

            objfrmSearchT.objThirdParty = mobjThridParty

            objfrmSearchT.ThirdPartyTypeID = 0

            objfrmSearchT.ShowDialog()

            If mobjThridParty.DocumentNumber <> Nothing Then

                Me.TextBox1.Text = mobjThridParty.DocumentNumber
                Me.Label3.Text = IIf(mobjThridParty.DocumentTypeID <> 4, mobjThridParty.LastName & " " &
                mobjThridParty.FirstName, mobjThridParty.FirstName)
                mintThirdIDNew = mobjThridParty.ID

            Else

                MsgBox("Debe seleccionar un tercero")
                Me.txtThirdParty.Focus()

            End If

            mobjThridParty = Nothing
            objfrmSearchT = Nothing

        End Sub

        Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
            Me.Close()
        End Sub

        Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim Dateclose As String


            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            oparams = New Collection
            odb.SPName = "sp_ChangeThirdParty"


            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            'verificar si existen cierres contables
            Dateclose = Me.ExistClose()
            If (MsgBox("La operación que usted realizará a continuación no puede ser reversada," & Chr(13) & "Esta seguro de continuar?", MsgBoxStyle.OkCancel, "ADVERTENCIA")) = MsgBoxResult.Ok Then

                If (Dateclose = "1") Then
                    If MsgBox("Desea Cambiar el saldo inicial del tercero?" & Chr(13) & "Esta operación no se puede reversar", MsgBoxStyle.OkCancel, "Reasignar tercero") = MsgBoxResult.Ok Then
                        'change Countablemovement and datesofaccountsReports
                        'Put parameters
                        AddParameter("@mintThirdIDNew", mintThirdIDNew, DbType.Int64)
                        AddParameter("@mintThirdID", mintThirdID, DbType.Int64)
                        AddParameter("@Transaction", 1, DbType.Int64)
                        AddParameter("@Date", Now(), DbType.DateTime)


                        If odb.ExecuteSP(oparams) Then
                            MsgBox("Se ha actualizado la información", MsgBoxStyle.OkOnly, "Reasignar terceros")
                        End If

                    Else
                        'change ContableMovement
                        AddParameter("@mintThirdIDNew", mintThirdIDNew, DbType.Int64)
                        AddParameter("@mintThirdID", mintThirdID, DbType.Int64)
                        AddParameter("@Transaction", 2, DbType.Int64)
                        AddParameter("@Date", Now(), DbType.DateTime)

                        If odb.ExecuteSP(oparams) Then
                            MsgBox("Se ha actualizado la información", MsgBoxStyle.OkOnly, "Reasignar terceros")
                        End If

                    End If
                Else
                    'Change ContableMovement after the date
                    AddParameter("@mintThirdIDNew", mintThirdIDNew, DbType.Int64)
                    AddParameter("@mintThirdID", mintThirdID, DbType.Int64)
                    AddParameter("@Transaction", 3, DbType.Int64)
                    AddParameter("@Date", Dateclose, DbType.DateTime)

                    If odb.ExecuteSP(oparams) Then
                        MsgBox("Se ha actualizado la información", MsgBoxStyle.OkOnly, "Reasignar terceros")
                    End If
                End If
            End If
        End Sub

        Private Function ExistClose() As String
            Dim dsFormts As DataSet
            Dim exist As Boolean
            'verificar si existe un cierre 
            Dim odb As DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & gstrBackOfficeUDLName
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.SPName = "sp_verifyClose"
            If odb.ExecuteSP() Then
                dsFormts = odb.Dataset
            End If
            Return dsFormts.Tables(0).Rows(0).Item("exist")
        End Function
        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oparams.Add(oParam)
        End Function
    End Class
End Namespace

