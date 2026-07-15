Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.Xml.Linq
Imports System.Linq
Imports System.Collections
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Drawing

Namespace Billing_IO
	Public Class frmEBManagement
		Inherits IntegraMenuUserC.ucIntegraBase


		Private oParams As Collection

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
		Friend WithEvents tbcFATrace As System.Windows.Forms.TabControl
		Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
		Friend WithEvents grdTrazaLog As System.Windows.Forms.DataGridView
		Friend WithEvents btnActualizar As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents CachedrptUniviajes1 As BackOffice.CachedrptUniviajes
		Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
		Friend WithEvents dteFechaIni As System.Windows.Forms.DateTimePicker
		Friend WithEvents dteFechaFin As System.Windows.Forms.DateTimePicker
		Friend WithEvents btnLimpiar As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents pnlInicial As System.Windows.Forms.GroupBox
		Friend WithEvents CachedrptUniviajes2 As BackOffice.CachedrptUniviajes
		Friend WithEvents cboDesgin As System.Windows.Forms.ComboBox
		Friend WithEvents CachedrptUniviajes3 As BackOffice.CachedrptUniviajes
		Friend WithEvents tlpMessages As System.Windows.Forms.ToolTip
		Friend WithEvents cboGDS As ComboBox
		Friend WithEvents Label5 As IntegraMenuUserC.uscLabel

		<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
			Me.components = New System.ComponentModel.Container()
			Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEBManagement))
			Me.tbcFATrace = New System.Windows.Forms.TabControl()
			Me.TabPage3 = New System.Windows.Forms.TabPage()
			Me.grdTrazaLog = New System.Windows.Forms.DataGridView()
			Me.pnlInicial = New System.Windows.Forms.GroupBox()
			Me.btnLimpiar = New IntegraMenuUserC.uscIntegraBoton()
			Me.btnActualizar = New IntegraMenuUserC.uscIntegraBoton()
			Me.Label2 = New IntegraMenuUserC.uscLabel()
			Me.Label3 = New IntegraMenuUserC.uscLabel()
			Me.dteFechaIni = New System.Windows.Forms.DateTimePicker()
			Me.dteFechaFin = New System.Windows.Forms.DateTimePicker()
			Me.cboGDS = New System.Windows.Forms.ComboBox()
			Me.Label5 = New IntegraMenuUserC.uscLabel()
			Me.CachedrptUniviajes1 = New BackOffice.CachedrptUniviajes()
			Me.CachedrptUniviajes2 = New BackOffice.CachedrptUniviajes()
			Me.cboDesgin = New System.Windows.Forms.ComboBox()
			Me.CachedrptUniviajes3 = New BackOffice.CachedrptUniviajes()
			Me.tlpMessages = New System.Windows.Forms.ToolTip(Me.components)
			Me.tbcFATrace.SuspendLayout()
			Me.TabPage3.SuspendLayout()
			CType(Me.grdTrazaLog, System.ComponentModel.ISupportInitialize).BeginInit()
			Me.pnlInicial.SuspendLayout()
			Me.SuspendLayout()
			'
			'imageList1
			'
			Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
			Me.imageList1.Images.SetKeyName(0, "add.png")
			Me.imageList1.Images.SetKeyName(1, "back.png")
			Me.imageList1.Images.SetKeyName(2, "cancel.png")
			Me.imageList1.Images.SetKeyName(3, "delete.png")
			Me.imageList1.Images.SetKeyName(4, "edit.png")
			Me.imageList1.Images.SetKeyName(5, "i.png")
			Me.imageList1.Images.SetKeyName(6, "next.png")
			Me.imageList1.Images.SetKeyName(7, "play.png")
			Me.imageList1.Images.SetKeyName(8, "save.png")
			Me.imageList1.Images.SetKeyName(9, "search.png")
			Me.imageList1.Images.SetKeyName(10, "settings.png")
			'
			'tbcFATrace
			'
			Me.tbcFATrace.Controls.Add(Me.TabPage3)
			Me.tbcFATrace.Dock = System.Windows.Forms.DockStyle.Fill
			Me.tbcFATrace.Location = New System.Drawing.Point(0, 56)
			Me.tbcFATrace.Name = "tbcFATrace"
			Me.tbcFATrace.SelectedIndex = 0
			Me.tbcFATrace.Size = New System.Drawing.Size(1074, 596)
			Me.tbcFATrace.TabIndex = 2
			'
			'TabPage3
			'
			Me.TabPage3.Controls.Add(Me.grdTrazaLog)
			Me.TabPage3.Controls.Add(Me.pnlInicial)
			Me.TabPage3.Location = New System.Drawing.Point(4, 22)
			Me.TabPage3.Name = "TabPage3"
			Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
			Me.TabPage3.Size = New System.Drawing.Size(1066, 570)
			Me.TabPage3.TabIndex = 0
			Me.TabPage3.Text = "Traza de Documentos anulados automáticamente"
			Me.TabPage3.UseVisualStyleBackColor = True
			'
			'grdTrazaLog
			'
			Me.grdTrazaLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
			Me.grdTrazaLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
			Me.grdTrazaLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
			Me.grdTrazaLog.Location = New System.Drawing.Point(6, 75)
			Me.grdTrazaLog.Name = "grdTrazaLog"
			Me.grdTrazaLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
			Me.grdTrazaLog.Size = New System.Drawing.Size(1052, 486)
			Me.grdTrazaLog.TabIndex = 0
			'
			'pnlInicial
			'
			Me.pnlInicial.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
			Me.pnlInicial.Controls.Add(Me.btnLimpiar)
			Me.pnlInicial.Controls.Add(Me.btnActualizar)
			Me.pnlInicial.Controls.Add(Me.Label2)
			Me.pnlInicial.Controls.Add(Me.Label3)
			Me.pnlInicial.Controls.Add(Me.dteFechaIni)
			Me.pnlInicial.Controls.Add(Me.dteFechaFin)
			Me.pnlInicial.Controls.Add(Me.cboGDS)
			Me.pnlInicial.Controls.Add(Me.Label5)
			Me.pnlInicial.Location = New System.Drawing.Point(6, 6)
			Me.pnlInicial.Name = "pnlInicial"
			Me.pnlInicial.Size = New System.Drawing.Size(1052, 63)
			Me.pnlInicial.TabIndex = 1
			Me.pnlInicial.TabStop = False
			Me.pnlInicial.Text = "Criterios de Selección"
			'
			'btnLimpiar
			'
			Me.btnLimpiar.Location = New System.Drawing.Point(382, 35)
			Me.btnLimpiar.Name = "btnLimpiar"
			Me.btnLimpiar.Size = New System.Drawing.Size(83, 21)
			Me.btnLimpiar.TabIndex = 17
			Me.btnLimpiar.Text = "Limpiar"
			Me.btnLimpiar.UseVisualStyleBackColor = True
			'
			'btnActualizar
			'
			Me.btnActualizar.Location = New System.Drawing.Point(293, 35)
			Me.btnActualizar.Name = "btnActualizar"
			Me.btnActualizar.Size = New System.Drawing.Size(83, 21)
			Me.btnActualizar.TabIndex = 0
			Me.btnActualizar.Text = "Actualizar"
			Me.btnActualizar.UseVisualStyleBackColor = True
			'
			'Label2
			'
			Me.Label2.AutoSize = True
			Me.Label2.Location = New System.Drawing.Point(102, 19)
			Me.Label2.Name = "Label2"
			Me.Label2.Size = New System.Drawing.Size(59, 13)
			Me.Label2.TabIndex = 13
			Me.Label2.Text = "Fecha final"
			'
			'Label3
			'
			Me.Label3.AutoSize = True
			Me.Label3.Location = New System.Drawing.Point(8, 19)
			Me.Label3.Name = "Label3"
			Me.Label3.Size = New System.Drawing.Size(67, 13)
			Me.Label3.TabIndex = 14
			Me.Label3.Text = "Fecha Inicial"
			'
			'dteFechaIni
			'
			Me.dteFechaIni.CustomFormat = "dd/MM/yyyy"
			Me.dteFechaIni.Format = System.Windows.Forms.DateTimePickerFormat.Custom
			Me.dteFechaIni.Location = New System.Drawing.Point(11, 36)
			Me.dteFechaIni.Name = "dteFechaIni"
			Me.dteFechaIni.Size = New System.Drawing.Size(88, 20)
			Me.dteFechaIni.TabIndex = 11
			'
			'dteFechaFin
			'
			Me.dteFechaFin.CustomFormat = "dd/MM/yyyy"
			Me.dteFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
			Me.dteFechaFin.Location = New System.Drawing.Point(105, 36)
			Me.dteFechaFin.Name = "dteFechaFin"
			Me.dteFechaFin.RightToLeftLayout = True
			Me.dteFechaFin.Size = New System.Drawing.Size(88, 20)
			Me.dteFechaFin.TabIndex = 12
			'
			'cboGDS
			'
			Me.cboGDS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
			Me.cboGDS.FormattingEnabled = True
			Me.cboGDS.Location = New System.Drawing.Point(199, 36)
			Me.cboGDS.Name = "cboGDS"
			Me.cboGDS.Size = New System.Drawing.Size(88, 21)
			Me.cboGDS.TabIndex = 16
			Me.cboGDS.Visible = False
			'
			'Label5
			'
			Me.Label5.AutoSize = True
			Me.Label5.Location = New System.Drawing.Point(203, 16)
			Me.Label5.Name = "Label5"
			Me.Label5.Size = New System.Drawing.Size(62, 13)
			Me.Label5.TabIndex = 13
			Me.Label5.Text = "Documento"
			Me.Label5.Visible = False
			'
			'cboDesgin
			'
			Me.cboDesgin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
			Me.cboDesgin.Location = New System.Drawing.Point(490, 29)
			Me.cboDesgin.Name = "cboDesgin"
			Me.cboDesgin.Size = New System.Drawing.Size(144, 21)
			Me.cboDesgin.TabIndex = 27
			'
			'tlpMessages
			'
			Me.tlpMessages.AutoPopDelay = 5000
			Me.tlpMessages.BackColor = System.Drawing.SystemColors.ControlLight
			Me.tlpMessages.InitialDelay = 200
			Me.tlpMessages.IsBalloon = True
			Me.tlpMessages.ReshowDelay = 100
			Me.tlpMessages.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
			Me.tlpMessages.ToolTipTitle = "Recuerde que..."
			'
			'frmEBManagement
			'
			Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
			Me.AutoSize = False
			Me.Controls.Add(Me.tbcFATrace)
			Me.Name = "frmEBManagement"
			Me.Size = New System.Drawing.Size(1074, 652)
			Me.Controls.SetChildIndex(Me.tbcFATrace, 0)
			Me.tbcFATrace.ResumeLayout(False)
			Me.TabPage3.ResumeLayout(False)
			CType(Me.grdTrazaLog, System.ComponentModel.ISupportInitialize).EndInit()
			Me.pnlInicial.ResumeLayout(False)
			Me.pnlInicial.PerformLayout()
			Me.ResumeLayout(False)

		End Sub

#End Region

#Region "Variable"
		Private mintRowCount As Integer
		Private mintReferenceID As Integer
		Private dsInvoice As DataSet
		Private dsInvoiceC As DataSet
		Private MontoLetras As String
		Private oReference As Billing.clsReference
		Public Event MostrarFacturas(ByVal FileIds As ArrayList, ByVal strCustomerDoc As String)
		Private mstrUser As String
		Public Property User As String
			Get
				Return mstrUser
			End Get
			Set(value As String)
				mstrUser = value
			End Set
		End Property

#End Region

		Private Sub frmEBManagement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
			gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

			gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
			gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
			gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

			Call gTlbSaveToolBarState(Me.Name)



		End Sub


		Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)

		End Sub

		Private Sub NewItem()

		End Sub

		Private Sub btnLimpiar_Click(sender As System.Object, e As System.EventArgs) Handles btnLimpiar.Click
			Me.grdTrazaLog.DataSource = Nothing

		End Sub

		Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
			oReference = New Billing.clsReference
			oReference.UdlFileName = "BackOffice.udl"
			oReference.TravelAgencyBranchId = gintTravelAgencyBranchID

			Dim dsdatos As New DataSet
			dsdatos = oReference.ListEBfailrLog(Me.dteFechaIni.Value.Date, dteFechaFin.Value.Date)
			If Not IsNothing(dsdatos) Then
				If dsdatos.Tables.Count > 0 Then
					If dsdatos.Tables(0).Rows.Count = 0 Then
						MessageBox.Show("No existen datos para la fecha seleccionada", "Traza Documentos anulados")
					End If
				End If
			End If

			Me.grdTrazaLog.DataSource = dsdatos.Tables(0)
		End Sub
	End Class

End Namespace
