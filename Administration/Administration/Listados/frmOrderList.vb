Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration
    Public Class frmOrderList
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
        Friend WithEvents grpOrder As System.Windows.Forms.GroupBox
        Friend WithEvents chkDocumento As System.Windows.Forms.CheckBox
        Friend WithEvents chkAlfabetico As System.Windows.Forms.CheckBox
        Friend WithEvents grpAgencia As System.Windows.Forms.GroupBox
        Friend WithEvents lblSucursal As System.Windows.Forms.Label
        Friend WithEvents chkOne As System.Windows.Forms.CheckBox
        Friend WithEvents chkAll As System.Windows.Forms.CheckBox
        Friend WithEvents cboListTravelAgencyBranch As System.Windows.Forms.ComboBox
        Friend WithEvents btnAceptar As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.grpOrder = New System.Windows.Forms.GroupBox()
            Me.chkAlfabetico = New System.Windows.Forms.CheckBox()
            Me.chkDocumento = New System.Windows.Forms.CheckBox()
            Me.grpAgencia = New System.Windows.Forms.GroupBox()
            Me.cboListTravelAgencyBranch = New System.Windows.Forms.ComboBox()
            Me.lblSucursal = New IntegraMenuUserC.uscLabel()
            Me.chkOne = New System.Windows.Forms.CheckBox()
            Me.chkAll = New System.Windows.Forms.CheckBox()
            Me.btnAceptar = New IntegraMenuUserC.uscIntegraBoton()
            Me.grpOrder.SuspendLayout()
            Me.grpAgencia.SuspendLayout()
            Me.SuspendLayout()
            '
            'grpOrder
            '
            Me.grpOrder.Controls.Add(Me.chkAlfabetico)
            Me.grpOrder.Controls.Add(Me.chkDocumento)
            Me.grpOrder.Location = New System.Drawing.Point(2, 3)
            Me.grpOrder.Name = "grpOrder"
            Me.grpOrder.Size = New System.Drawing.Size(298, 74)
            Me.grpOrder.TabIndex = 0
            Me.grpOrder.TabStop = False
            Me.grpOrder.Text = "Ordenamiento"
            '
            'chkAlfabetico
            '
            Me.chkAlfabetico.Location = New System.Drawing.Point(163, 28)
            Me.chkAlfabetico.Name = "chkAlfabetico"
            Me.chkAlfabetico.Size = New System.Drawing.Size(125, 27)
            Me.chkAlfabetico.TabIndex = 1
            Me.chkAlfabetico.Text = "Alfabetico"
            '
            'chkDocumento
            '
            Me.chkDocumento.Checked = True
            Me.chkDocumento.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkDocumento.Location = New System.Drawing.Point(19, 28)
            Me.chkDocumento.Name = "chkDocumento"
            Me.chkDocumento.Size = New System.Drawing.Size(125, 27)
            Me.chkDocumento.TabIndex = 0
            Me.chkDocumento.Text = "Por Documento"
            '
            'grpAgencia
            '
            Me.grpAgencia.Controls.Add(Me.cboListTravelAgencyBranch)
            Me.grpAgencia.Controls.Add(Me.lblSucursal)
            Me.grpAgencia.Controls.Add(Me.chkOne)
            Me.grpAgencia.Controls.Add(Me.chkAll)
            Me.grpAgencia.Location = New System.Drawing.Point(2, 80)
            Me.grpAgencia.Name = "grpAgencia"
            Me.grpAgencia.Size = New System.Drawing.Size(298, 83)
            Me.grpAgencia.TabIndex = 1
            Me.grpAgencia.TabStop = False
            Me.grpAgencia.Text = "Oficinas"
            '
            'cboListTravelAgencyBranch
            '
            Me.cboListTravelAgencyBranch.Location = New System.Drawing.Point(86, 51)
            Me.cboListTravelAgencyBranch.Name = "cboListTravelAgencyBranch"
            Me.cboListTravelAgencyBranch.Size = New System.Drawing.Size(192, 24)
            Me.cboListTravelAgencyBranch.TabIndex = 3
            Me.cboListTravelAgencyBranch.Visible = False
            '
            'lblSucursal
            '
            Me.lblSucursal.Location = New System.Drawing.Point(16, 54)
            Me.lblSucursal.Name = "lblSucursal"
            Me.lblSucursal.Size = New System.Drawing.Size(67, 19)
            Me.lblSucursal.TabIndex = 2
            Me.lblSucursal.Text = "Sucursal"
            Me.lblSucursal.Visible = False
            '
            'chkOne
            '
            Me.chkOne.Location = New System.Drawing.Point(163, 18)
            Me.chkOne.Name = "chkOne"
            Me.chkOne.Size = New System.Drawing.Size(115, 28)
            Me.chkOne.TabIndex = 1
            Me.chkOne.Text = "Una Oficina"
            '
            'chkAll
            '
            Me.chkAll.Checked = True
            Me.chkAll.CheckState = System.Windows.Forms.CheckState.Checked
            Me.chkAll.Location = New System.Drawing.Point(19, 18)
            Me.chkAll.Name = "chkAll"
            Me.chkAll.Size = New System.Drawing.Size(67, 28)
            Me.chkAll.TabIndex = 0
            Me.chkAll.Text = "Todas"
            '
            'btnAceptar
            '
            Me.btnAceptar.Location = New System.Drawing.Point(210, 170)
            Me.btnAceptar.Name = "btnAceptar"
            Me.btnAceptar.Size = New System.Drawing.Size(90, 26)
            Me.btnAceptar.TabIndex = 2
            Me.btnAceptar.Text = "Aceptar"
            '
            'frmOrderList
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
            Me.ClientSize = New System.Drawing.Size(337, 223)
            Me.Controls.Add(Me.btnAceptar)
            Me.Controls.Add(Me.grpAgencia)
            Me.Controls.Add(Me.grpOrder)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
            Me.Name = "frmOrderList"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Seleccion Reporte"
            Me.grpOrder.ResumeLayout(False)
            Me.grpAgencia.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region
        Dim intOrderList As Integer
        Dim intAgency As Integer
        Public Property OrderList() As Integer
            Get
                Return intOrderList
            End Get
            Set(ByVal Value As Integer)
                intOrderList = Value
            End Set
        End Property
        Public Property Agency() As Integer
            Get
                Return intAgency
            End Get
            Set(ByVal Value As Integer)
                intAgency = Value
            End Set
        End Property

        Private Sub chkOne_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOne.CheckedChanged
            If chkOne.Checked = True Then
                chkAll.Checked = False
                lblSucursal.Visible = True
                cboListTravelAgencyBranch.Visible = True
            End If
            Dim dsTravelAgencyBranches As New DataSet
            Dim tblBranches As New DataTable("Branches")
            tblBranches.Columns.Add("ID", System.Type.GetType("System.Int32"))
            tblBranches.Columns.Add("Name", System.Type.GetType("System.String"))
            dsTravelAgencyBranches.Tables.Add(tblBranches)
            Dim dsCopy As DataSet = dsTravelAgencyBranches.Clone()

            Dim objOficce As Object

            For Each objOficce In gcolTravelAgencyBranches

                Dim drNewRow As DataRow = _
                    dsTravelAgencyBranches.Tables("Branches").NewRow

                drNewRow("ID") = objOficce.ID
                drNewRow("Name") = objOficce.Name
                dsTravelAgencyBranches.Tables("Branches").Rows.Add(drNewRow)

                Dim drNewRow1 As DataRow = _
                                dsCopy.Tables("Branches").NewRow

                drNewRow1("ID") = objOficce.ID
                drNewRow1("Name") = objOficce.Name
                dsCopy.Tables("Branches").Rows.Add(drNewRow1)

            Next
            objOficce = Nothing
            Me.cboListTravelAgencyBranch.DataSource = dsTravelAgencyBranches.Tables(0)
            Me.cboListTravelAgencyBranch.DisplayMember = "Name"
            Me.cboListTravelAgencyBranch.ValueMember = "ID"

        End Sub

        Private Sub chkDocumento_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDocumento.CheckedChanged
            If chkDocumento.Checked = True Then
                chkAlfabetico.Checked = False
            Else
                chkAlfabetico.Checked = True
            End If
        End Sub

        Private Sub chkAlfabetico_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAlfabetico.CheckedChanged
            If chkAlfabetico.Checked = True Then
                chkDocumento.Checked = False
            End If
        End Sub

        Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
            If chkAll.Checked = True Then
                chkOne.Checked = False
                lblSucursal.Visible = False
                cboListTravelAgencyBranch.Visible = False
            Else
                chkOne.Checked = True
                lblSucursal.Visible = True
                cboListTravelAgencyBranch.Visible = True
            End If
        End Sub

        Private Sub btnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAceptar.Click
            If chkDocumento.Checked = True Then
                Me.OrderList = 0
            Else
                Me.OrderList = 1
            End If
            If chkAll.Checked = True Then
                Me.Agency = 0
            Else
                Me.Agency = Me.cboListTravelAgencyBranch.SelectedValue
            End If
            Me.Hide()
        End Sub

        Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Me.Hide()
        End Sub

        Private Sub frmOrderList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        End Sub
    End Class

End Namespace
