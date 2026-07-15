Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration


    Public Class DataDianElectronicBilling
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private components As System.ComponentModel.IContainer
        Public Sub New()
            InitializeComponent()
        End Sub

        Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Not (components Is Nothing) Then
                    components.Dispose()
                End If
            End If
            MyBase.Dispose(disposing)
        End Sub
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DataDianElectronicBilling))
            Me.GroupBoxPayments = New System.Windows.Forms.GroupBox()
            Me.UscLabel6 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel5 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel4 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel3 = New IntegraMenuUserC.uscLabel()
            Me.ComboFormAC = New System.Windows.Forms.ComboBox()
            Me.ComboFormCH = New System.Windows.Forms.ComboBox()
            Me.ComboFormCC = New System.Windows.Forms.ComboBox()
            Me.ComboFormCash = New System.Windows.Forms.ComboBox()
            Me.ComboModeAC = New System.Windows.Forms.ComboBox()
            Me.ComboModeCh = New System.Windows.Forms.ComboBox()
            Me.ComboModeCC = New System.Windows.Forms.ComboBox()
            Me.cboModePayCash = New System.Windows.Forms.ComboBox()
            Me.UscLabel2 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel1 = New IntegraMenuUserC.uscLabel()
            Me.lblTitlePayments = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.UscLabelCodeDian = New IntegraMenuUserC.uscLabel()
            Me.ComboBoxTypeProduct = New System.Windows.Forms.ComboBox()
            Me.UscLabelDianTypeCodeProduct = New IntegraMenuUserC.uscLabel()
            Me.UscLabelTypeProduct = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.RadioButtonPhase2 = New System.Windows.Forms.RadioButton()
            Me.RadioButtonPhase1 = New System.Windows.Forms.RadioButton()
            Me.GroupBox3 = New System.Windows.Forms.GroupBox()
            Me.TextBoxCredit = New System.Windows.Forms.TextBox()
            Me.TextBoxDebit = New System.Windows.Forms.TextBox()
            Me.TextContingency = New System.Windows.Forms.TextBox()
            Me.UscLabel10 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel9 = New IntegraMenuUserC.uscLabel()
            Me.TextBoxNational = New System.Windows.Forms.TextBox()
            Me.UscLabel8 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel7 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel11 = New IntegraMenuUserC.uscLabel()
            Me.UscLabel12 = New IntegraMenuUserC.uscLabel()
            Me.chkActivaContingencia = New System.Windows.Forms.CheckBox()
            Me.GroupBoxPayments.SuspendLayout()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            Me.GroupBox3.SuspendLayout()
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
            'GroupBoxPayments
            '
            Me.GroupBoxPayments.Controls.Add(Me.UscLabel6)
            Me.GroupBoxPayments.Controls.Add(Me.UscLabel5)
            Me.GroupBoxPayments.Controls.Add(Me.UscLabel4)
            Me.GroupBoxPayments.Controls.Add(Me.UscLabel3)
            Me.GroupBoxPayments.Controls.Add(Me.ComboFormAC)
            Me.GroupBoxPayments.Controls.Add(Me.ComboFormCH)
            Me.GroupBoxPayments.Controls.Add(Me.ComboFormCC)
            Me.GroupBoxPayments.Controls.Add(Me.ComboFormCash)
            Me.GroupBoxPayments.Controls.Add(Me.ComboModeAC)
            Me.GroupBoxPayments.Controls.Add(Me.ComboModeCh)
            Me.GroupBoxPayments.Controls.Add(Me.ComboModeCC)
            Me.GroupBoxPayments.Controls.Add(Me.cboModePayCash)
            Me.GroupBoxPayments.Controls.Add(Me.UscLabel2)
            Me.GroupBoxPayments.Controls.Add(Me.UscLabel1)
            Me.GroupBoxPayments.Controls.Add(Me.lblTitlePayments)
            Me.GroupBoxPayments.Location = New System.Drawing.Point(23, 76)
            Me.GroupBoxPayments.Name = "GroupBoxPayments"
            Me.GroupBoxPayments.Size = New System.Drawing.Size(910, 220)
            Me.GroupBoxPayments.TabIndex = 10
            Me.GroupBoxPayments.TabStop = False
            Me.GroupBoxPayments.Text = "Medios de Pago"
            '
            'UscLabel6
            '
            Me.UscLabel6.AutoSize = True
            Me.UscLabel6.Location = New System.Drawing.Point(41, 175)
            Me.UscLabel6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel6.Name = "UscLabel6"
            Me.UscLabel6.Size = New System.Drawing.Size(108, 17)
            Me.UscLabel6.TabIndex = 139
            Me.UscLabel6.Text = "Crédito Agencia"
            '
            'UscLabel5
            '
            Me.UscLabel5.AutoSize = True
            Me.UscLabel5.Location = New System.Drawing.Point(41, 142)
            Me.UscLabel5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel5.Name = "UscLabel5"
            Me.UscLabel5.Size = New System.Drawing.Size(57, 17)
            Me.UscLabel5.TabIndex = 139
            Me.UscLabel5.Text = "Cheque"
            '
            'UscLabel4
            '
            Me.UscLabel4.AutoSize = True
            Me.UscLabel4.Location = New System.Drawing.Point(41, 109)
            Me.UscLabel4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel4.Name = "UscLabel4"
            Me.UscLabel4.Size = New System.Drawing.Size(122, 17)
            Me.UscLabel4.TabIndex = 139
            Me.UscLabel4.Text = "Tarjeta de Crédito"
            '
            'UscLabel3
            '
            Me.UscLabel3.AutoSize = True
            Me.UscLabel3.Location = New System.Drawing.Point(41, 76)
            Me.UscLabel3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel3.Name = "UscLabel3"
            Me.UscLabel3.Size = New System.Drawing.Size(58, 17)
            Me.UscLabel3.TabIndex = 138
            Me.UscLabel3.Text = "Efectivo"
            '
            'ComboFormAC
            '
            Me.ComboFormAC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboFormAC.Location = New System.Drawing.Point(611, 175)
            Me.ComboFormAC.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboFormAC.Name = "ComboFormAC"
            Me.ComboFormAC.Size = New System.Drawing.Size(242, 25)
            Me.ComboFormAC.TabIndex = 137
            '
            'ComboFormCH
            '
            Me.ComboFormCH.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboFormCH.Location = New System.Drawing.Point(611, 142)
            Me.ComboFormCH.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboFormCH.Name = "ComboFormCH"
            Me.ComboFormCH.Size = New System.Drawing.Size(242, 25)
            Me.ComboFormCH.TabIndex = 136
            '
            'ComboFormCC
            '
            Me.ComboFormCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboFormCC.Location = New System.Drawing.Point(611, 109)
            Me.ComboFormCC.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboFormCC.Name = "ComboFormCC"
            Me.ComboFormCC.Size = New System.Drawing.Size(242, 25)
            Me.ComboFormCC.TabIndex = 135
            '
            'ComboFormCash
            '
            Me.ComboFormCash.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboFormCash.Location = New System.Drawing.Point(611, 76)
            Me.ComboFormCash.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboFormCash.Name = "ComboFormCash"
            Me.ComboFormCash.Size = New System.Drawing.Size(242, 25)
            Me.ComboFormCash.TabIndex = 134
            '
            'ComboModeAC
            '
            Me.ComboModeAC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboModeAC.Location = New System.Drawing.Point(303, 175)
            Me.ComboModeAC.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboModeAC.Name = "ComboModeAC"
            Me.ComboModeAC.Size = New System.Drawing.Size(242, 25)
            Me.ComboModeAC.TabIndex = 133
            '
            'ComboModeCh
            '
            Me.ComboModeCh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboModeCh.Location = New System.Drawing.Point(303, 142)
            Me.ComboModeCh.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboModeCh.Name = "ComboModeCh"
            Me.ComboModeCh.Size = New System.Drawing.Size(242, 25)
            Me.ComboModeCh.TabIndex = 132
            '
            'ComboModeCC
            '
            Me.ComboModeCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboModeCC.Location = New System.Drawing.Point(303, 109)
            Me.ComboModeCC.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboModeCC.Name = "ComboModeCC"
            Me.ComboModeCC.Size = New System.Drawing.Size(242, 25)
            Me.ComboModeCC.TabIndex = 131
            '
            'cboModePayCash
            '
            Me.cboModePayCash.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboModePayCash.Location = New System.Drawing.Point(303, 76)
            Me.cboModePayCash.Margin = New System.Windows.Forms.Padding(4)
            Me.cboModePayCash.Name = "cboModePayCash"
            Me.cboModePayCash.Size = New System.Drawing.Size(242, 25)
            Me.cboModePayCash.TabIndex = 130
            '
            'UscLabel2
            '
            Me.UscLabel2.AutoSize = True
            Me.UscLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.UscLabel2.Location = New System.Drawing.Point(300, 39)
            Me.UscLabel2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel2.Name = "UscLabel2"
            Me.UscLabel2.Size = New System.Drawing.Size(157, 17)
            Me.UscLabel2.TabIndex = 3
            Me.UscLabel2.Text = "Medio de Pago DIAN"
            '
            'UscLabel1
            '
            Me.UscLabel1.AutoSize = True
            Me.UscLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.UscLabel1.Location = New System.Drawing.Point(608, 39)
            Me.UscLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel1.Name = "UscLabel1"
            Me.UscLabel1.Size = New System.Drawing.Size(159, 17)
            Me.UscLabel1.TabIndex = 2
            Me.UscLabel1.Text = "Forma de Pago DIAN"
            '
            'lblTitlePayments
            '
            Me.lblTitlePayments.AutoSize = True
            Me.lblTitlePayments.BackColor = System.Drawing.SystemColors.Control
            Me.lblTitlePayments.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.lblTitlePayments.ForeColor = System.Drawing.SystemColors.ControlText
            Me.lblTitlePayments.Location = New System.Drawing.Point(30, 39)
            Me.lblTitlePayments.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.lblTitlePayments.Name = "lblTitlePayments"
            Me.lblTitlePayments.Size = New System.Drawing.Size(180, 17)
            Me.lblTitlePayments.TabIndex = 1
            Me.lblTitlePayments.Text = "Medios de Pago Finance"
            '
            'GroupBox1
            '
            Me.GroupBox1.Controls.Add(Me.UscLabelCodeDian)
            Me.GroupBox1.Controls.Add(Me.ComboBoxTypeProduct)
            Me.GroupBox1.Controls.Add(Me.UscLabelDianTypeCodeProduct)
            Me.GroupBox1.Controls.Add(Me.UscLabelTypeProduct)
            Me.GroupBox1.Location = New System.Drawing.Point(23, 302)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(910, 105)
            Me.GroupBox1.TabIndex = 11
            Me.GroupBox1.TabStop = False
            Me.GroupBox1.Text = "Tipo Codigo de Producto"
            '
            'UscLabelCodeDian
            '
            Me.UscLabelCodeDian.AutoSize = True
            Me.UscLabelCodeDian.Location = New System.Drawing.Point(300, 71)
            Me.UscLabelCodeDian.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabelCodeDian.Name = "UscLabelCodeDian"
            Me.UscLabelCodeDian.Size = New System.Drawing.Size(0, 17)
            Me.UscLabelCodeDian.TabIndex = 142
            '
            'ComboBoxTypeProduct
            '
            Me.ComboBoxTypeProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxTypeProduct.Location = New System.Drawing.Point(303, 32)
            Me.ComboBoxTypeProduct.Margin = New System.Windows.Forms.Padding(4)
            Me.ComboBoxTypeProduct.Name = "ComboBoxTypeProduct"
            Me.ComboBoxTypeProduct.Size = New System.Drawing.Size(307, 25)
            Me.ComboBoxTypeProduct.TabIndex = 140
            '
            'UscLabelDianTypeCodeProduct
            '
            Me.UscLabelDianTypeCodeProduct.AutoSize = True
            Me.UscLabelDianTypeCodeProduct.Location = New System.Drawing.Point(41, 71)
            Me.UscLabelDianTypeCodeProduct.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabelDianTypeCodeProduct.Name = "UscLabelDianTypeCodeProduct"
            Me.UscLabelDianTypeCodeProduct.Size = New System.Drawing.Size(92, 17)
            Me.UscLabelDianTypeCodeProduct.TabIndex = 141
            Me.UscLabelDianTypeCodeProduct.Text = "Codigo DIAN:"
            '
            'UscLabelTypeProduct
            '
            Me.UscLabelTypeProduct.AutoSize = True
            Me.UscLabelTypeProduct.Location = New System.Drawing.Point(41, 40)
            Me.UscLabelTypeProduct.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabelTypeProduct.Name = "UscLabelTypeProduct"
            Me.UscLabelTypeProduct.Size = New System.Drawing.Size(165, 17)
            Me.UscLabelTypeProduct.TabIndex = 140
            Me.UscLabelTypeProduct.Text = "Tipo Codigo de Producto"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.RadioButtonPhase2)
            Me.GroupBox2.Controls.Add(Me.RadioButtonPhase1)
            Me.GroupBox2.Location = New System.Drawing.Point(23, 413)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(910, 75)
            Me.GroupBox2.TabIndex = 142
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Fase"
            '
            'RadioButtonPhase2
            '
            Me.RadioButtonPhase2.AutoSize = True
            Me.RadioButtonPhase2.Checked = True
            Me.RadioButtonPhase2.Location = New System.Drawing.Point(497, 34)
            Me.RadioButtonPhase2.Name = "RadioButtonPhase2"
            Me.RadioButtonPhase2.Size = New System.Drawing.Size(72, 21)
            Me.RadioButtonPhase2.TabIndex = 1
            Me.RadioButtonPhase2.TabStop = True
            Me.RadioButtonPhase2.Text = "Fase 2"
            Me.RadioButtonPhase2.UseVisualStyleBackColor = True
            '
            'RadioButtonPhase1
            '
            Me.RadioButtonPhase1.AutoSize = True
            Me.RadioButtonPhase1.Location = New System.Drawing.Point(303, 34)
            Me.RadioButtonPhase1.Name = "RadioButtonPhase1"
            Me.RadioButtonPhase1.Size = New System.Drawing.Size(72, 21)
            Me.RadioButtonPhase1.TabIndex = 0
            Me.RadioButtonPhase1.TabStop = True
            Me.RadioButtonPhase1.Text = "Fase 1"
            Me.RadioButtonPhase1.UseVisualStyleBackColor = True
            '
            'GroupBox3
            '
            Me.GroupBox3.Controls.Add(Me.chkActivaContingencia)
            Me.GroupBox3.Controls.Add(Me.TextBoxCredit)
            Me.GroupBox3.Controls.Add(Me.TextBoxDebit)
            Me.GroupBox3.Controls.Add(Me.TextContingency)
            Me.GroupBox3.Controls.Add(Me.UscLabel10)
            Me.GroupBox3.Controls.Add(Me.UscLabel9)
            Me.GroupBox3.Controls.Add(Me.TextBoxNational)
            Me.GroupBox3.Controls.Add(Me.UscLabel8)
            Me.GroupBox3.Controls.Add(Me.UscLabel7)
            Me.GroupBox3.Controls.Add(Me.UscLabel11)
            Me.GroupBox3.Controls.Add(Me.UscLabel12)
            Me.GroupBox3.Location = New System.Drawing.Point(23, 494)
            Me.GroupBox3.Name = "GroupBox3"
            Me.GroupBox3.Size = New System.Drawing.Size(910, 194)
            Me.GroupBox3.TabIndex = 143
            Me.GroupBox3.TabStop = False
            Me.GroupBox3.Text = "Homologación Codigo DIAN Documentos"
            '
            'TextBoxCredit
            '
            Me.TextBoxCredit.Location = New System.Drawing.Point(303, 152)
            Me.TextBoxCredit.MaxLength = 3
            Me.TextBoxCredit.Name = "TextBoxCredit"
            Me.TextBoxCredit.Size = New System.Drawing.Size(85, 23)
            Me.TextBoxCredit.TabIndex = 152
            '
            'TextBoxDebit
            '
            Me.TextBoxDebit.Location = New System.Drawing.Point(303, 123)
            Me.TextBoxDebit.MaxLength = 3
            Me.TextBoxDebit.Name = "TextBoxDebit"
            Me.TextBoxDebit.Size = New System.Drawing.Size(85, 23)
            Me.TextBoxDebit.TabIndex = 151
            '
            'TextContingency
            '
            Me.TextContingency.Location = New System.Drawing.Point(303, 94)
            Me.TextContingency.MaxLength = 3
            Me.TextContingency.Name = "TextContingency"
            Me.TextContingency.Size = New System.Drawing.Size(85, 23)
            Me.TextContingency.TabIndex = 150
            '
            'UscLabel10
            '
            Me.UscLabel10.AutoSize = True
            Me.UscLabel10.Location = New System.Drawing.Point(41, 152)
            Me.UscLabel10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel10.Name = "UscLabel10"
            Me.UscLabel10.Size = New System.Drawing.Size(87, 17)
            Me.UscLabel10.TabIndex = 149
            Me.UscLabel10.Text = "Nota Crédito"
            '
            'UscLabel9
            '
            Me.UscLabel9.AutoSize = True
            Me.UscLabel9.Location = New System.Drawing.Point(41, 123)
            Me.UscLabel9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel9.Name = "UscLabel9"
            Me.UscLabel9.Size = New System.Drawing.Size(83, 17)
            Me.UscLabel9.TabIndex = 148
            Me.UscLabel9.Text = "Nota Débito"
            '
            'TextBoxNational
            '
            Me.TextBoxNational.Location = New System.Drawing.Point(303, 65)
            Me.TextBoxNational.MaxLength = 3
            Me.TextBoxNational.Name = "TextBoxNational"
            Me.TextBoxNational.Size = New System.Drawing.Size(85, 23)
            Me.TextBoxNational.TabIndex = 144
            '
            'UscLabel8
            '
            Me.UscLabel8.AutoSize = True
            Me.UscLabel8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.UscLabel8.Location = New System.Drawing.Point(300, 34)
            Me.UscLabel8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel8.Name = "UscLabel8"
            Me.UscLabel8.Size = New System.Drawing.Size(99, 17)
            Me.UscLabel8.TabIndex = 143
            Me.UscLabel8.Text = "Codigo DIAN"
            '
            'UscLabel7
            '
            Me.UscLabel7.AutoSize = True
            Me.UscLabel7.Location = New System.Drawing.Point(41, 94)
            Me.UscLabel7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel7.Name = "UscLabel7"
            Me.UscLabel7.Size = New System.Drawing.Size(162, 17)
            Me.UscLabel7.TabIndex = 142
            Me.UscLabel7.Text = "Factura de Contingencia"
            '
            'UscLabel11
            '
            Me.UscLabel11.AutoSize = True
            Me.UscLabel11.Location = New System.Drawing.Point(41, 65)
            Me.UscLabel11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel11.Name = "UscLabel11"
            Me.UscLabel11.Size = New System.Drawing.Size(176, 17)
            Me.UscLabel11.TabIndex = 141
            Me.UscLabel11.Text = "Factura de Venta Nacional"
            '
            'UscLabel12
            '
            Me.UscLabel12.AutoSize = True
            Me.UscLabel12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
            Me.UscLabel12.Location = New System.Drawing.Point(30, 34)
            Me.UscLabel12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
            Me.UscLabel12.Name = "UscLabel12"
            Me.UscLabel12.Size = New System.Drawing.Size(89, 17)
            Me.UscLabel12.TabIndex = 140
            Me.UscLabel12.Text = "Documento"
            '
            'chkActivaContingencia
            '
            Me.chkActivaContingencia.AutoSize = True
            Me.chkActivaContingencia.Location = New System.Drawing.Point(445, 93)
            Me.chkActivaContingencia.Name = "chkActivaContingencia"
            Me.chkActivaContingencia.Size = New System.Drawing.Size(200, 21)
            Me.chkActivaContingencia.TabIndex = 153
            Me.chkActivaContingencia.Text = "Activación de Contingencia"
            Me.chkActivaContingencia.UseVisualStyleBackColor = True
            '
            'DataDianElectronicBilling
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.GroupBox3)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Controls.Add(Me.GroupBoxPayments)
            Me.Name = "DataDianElectronicBilling"
            Me.Size = New System.Drawing.Size(968, 721)
            Me.Controls.SetChildIndex(Me.GroupBoxPayments, 0)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.GroupBox3, 0)
            Me.GroupBoxPayments.ResumeLayout(False)
            Me.GroupBoxPayments.PerformLayout()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            Me.GroupBox2.PerformLayout()
            Me.GroupBox3.ResumeLayout(False)
            Me.GroupBox3.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents GroupBoxPayments As Windows.Forms.GroupBox
        Friend WithEvents lblTitlePayments As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel2 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel1 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel6 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel5 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel4 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel3 As IntegraMenuUserC.uscLabel
        Friend WithEvents ComboFormAC As Windows.Forms.ComboBox
        Friend WithEvents ComboFormCH As Windows.Forms.ComboBox
        Friend WithEvents ComboFormCC As Windows.Forms.ComboBox
        Friend WithEvents ComboFormCash As Windows.Forms.ComboBox
        Friend WithEvents ComboModeAC As Windows.Forms.ComboBox
        Friend WithEvents ComboModeCh As Windows.Forms.ComboBox
        Friend WithEvents ComboModeCC As Windows.Forms.ComboBox
        Friend WithEvents cboModePayCash As Windows.Forms.ComboBox
        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents ComboBoxTypeProduct As Windows.Forms.ComboBox
        Friend WithEvents UscLabelDianTypeCodeProduct As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabelTypeProduct As IntegraMenuUserC.uscLabel
        Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
        Friend WithEvents RadioButtonPhase2 As Windows.Forms.RadioButton
        Friend WithEvents RadioButtonPhase1 As Windows.Forms.RadioButton
        Friend WithEvents GroupBox3 As Windows.Forms.GroupBox
        Friend WithEvents UscLabel11 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel12 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel8 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel7 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel10 As IntegraMenuUserC.uscLabel
        Friend WithEvents UscLabel9 As IntegraMenuUserC.uscLabel
        Friend WithEvents TextBoxNational As Windows.Forms.TextBox

        Private ds_typeproduct As New DataSet()

        Private Sub DataDianElectronicBilling_Load(sender As Object, e As EventArgs) Handles MyBase.Load




            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)


            LoadFormPayDian()
            LoadModePayDian()
            LoadTypeProductsDian()

            SetDataCompany()




        End Sub



        Private Sub SetDataCompany()
            Dim ds As New DataSet()
            Dim objCompanies As New CountableCompanies.clsCountableCompanies With {
                       .UdlFileName = gstrBackOfficeUDLName
                   }
            ds = objCompanies.loadDataDian()
            If (ds.Tables(0).Rows.Count > 0) Then
                SetCodeDocumentDian(ds.Tables(0).Rows)
            End If
            If (ds.Tables(1).Rows.Count > 0) Then
                SetFormsModesPay(ds.Tables(1).Rows)
            End If
            If (ds.Tables(2).Rows.Count > 0) Then
                SetProductPhase(ds.Tables(2).Rows)
            End If



        End Sub

        Private Sub SetProductPhase(rows As DataRowCollection)
            Dim product_selec As Int32
            Dim phase As String = ""
            Dim codeprod As String = ""
            phase = rows(0)("Phase").ToString()
            product_selec = rows(0)("productdian")
            codeprod = rows(0)("Code").ToString()
            ComboBoxTypeProduct.SelectedValue = product_selec
            UscLabelCodeDian.Text = codeprod
            If phase.Equals("Fase 1") Then
                RadioButtonPhase1.Checked = True

            Else
                RadioButtonPhase2.Checked = True
            End If

            chkActivaContingencia.Checked = rows(0).Item("Contingencia")

        End Sub

        Private Sub SetFormsModesPay(rows As DataRowCollection)
            For Each dr As DataRow In rows
                Dim modesdian As Int32
                Dim formdian As Int32
                If Not IsNothing(dr) Then



                    modesdian = IIf(dr("modesdian").ToString.Equals(""), 0, dr("modesdian"))
                    formdian = IIf(dr("formdian").ToString.Equals(""), 0, dr("formdian"))

                    Select Case dr("Code").ToString()

                        Case "CA"
                            cboModePayCash.SelectedValue = modesdian
                            ComboFormCash.SelectedValue = formdian
                        Case "CC"
                            ComboModeCC.SelectedValue = modesdian
                            ComboFormCC.SelectedValue = formdian
                        Case "CH"
                            ComboModeCh.SelectedValue = modesdian
                            ComboFormCH.SelectedValue = formdian
                        Case "CR"
                            ComboModeAC.SelectedValue = modesdian
                            ComboFormAC.SelectedValue = formdian
                    End Select

                End If
            Next
        End Sub

        Private Sub SetCodeDocumentDian(rows As DataRowCollection)
            For Each dr As DataRow In rows
                Dim codedian As String = ""
                codedian = dr("codedian").ToString()

                Select Case dr("idaccounting").ToString()

                    Case "1"
                        TextBoxNational.Text = codedian
                    Case "2"
                        TextBoxDebit.Text = codedian
                    Case "3"
                        TextBoxCredit.Text = codedian
                    Case "82"
                        TextContingency.Text = codedian

                End Select


            Next

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 7 'Grabar
                    Save()
                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub Save()

            If (ValidateForm()) Then

                Try


                    Dim objCompanies As New CountableCompanies.clsCountableCompanies With {
                        .UdlFileName = gstrBackOfficeUDLName,
                        .NameCom = "Configuración Facturación Electrónica"
                    }
                    objCompanies.savePaymentsDianMode(cboModePayCash.SelectedValue, ComboModeCC.SelectedValue, ComboModeCh.SelectedValue, ComboModeAC.SelectedValue, gstrUsuario)
                    objCompanies.savePaymentsDianForm(ComboFormCash.SelectedValue, ComboFormCC.SelectedValue, ComboFormCH.SelectedValue, ComboFormAC.SelectedValue, gstrUsuario)
                    objCompanies.SaveCompanyDataFE(RadioButtonPhase1.Checked, ComboBoxTypeProduct.SelectedValue, chkActivaContingencia.Checked)
                    objCompanies.saveDocumentsTypeDian(TextBoxNational.Text, TextContingency.Text, TextBoxCredit.Text, TextBoxDebit.Text)
                    MessageBox.Show("Se Actualizó la información Correctamente.")

                Catch ex As Exception
                    MessageBox.Show("Se genero un error al guardar la información." + ex.Message)


                End Try
            End If


        End Sub

        Private Function ValidateForm() As Boolean
            Dim message As String = ""
            Dim validate As Boolean = True
            If (Not Validatechecks()) Then
                message += "Los campos de medios de pago son obligatorios."
                validate = False
            End If
            If (TextBoxNational.Text.Equals("") Or TextContingency.Text.Equals("") Or TextBoxCredit.Text.Equals("") Or TextBoxDebit.Text.Equals("")) Then
                message += "Los campos para homologar códigos de documentos de la Dian es obligatorio"
                validate = False
            End If
            If Not validate Then
                MessageBox.Show(message)
            End If
            Return validate


        End Function

        Private Function Validatechecks() As Boolean
            Dim res As Boolean
            res = True
            For Each cmb As Control In GroupBoxPayments.Controls
                If (TypeOf cmb Is ComboBox) Then
                    If CType(cmb, ComboBox).SelectedValue = 0 Then
                        res = False
                        Exit For
                    End If


                End If
            Next
            Return res

        End Function

        Private Sub LoadTypeProductsDian()


            Dim clsbasictable As New BasicTables.clsBasicTable With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            ds_typeproduct = clsbasictable.LoadTypesProductDian()
            ComboBoxTypeProduct.DataSource = ds_typeproduct.Tables(0)
            ComboBoxTypeProduct.DisplayMember = "nombre"
            ComboBoxTypeProduct.ValueMember = "id"
            UscLabelCodeDian.Text = ds_typeproduct.Tables(0).Rows(0)("codigo").ToString()

        End Sub

        Private Sub LoadModePayDian()
            Dim ds_paymentmode As New DataSet()

            Dim clsbasictable As New BasicTables.clsBasicTable With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            ds_paymentmode = clsbasictable.LoadPaymentMode()
            SetComboBox(ds_paymentmode, "Mode")

        End Sub



        Private Sub LoadFormPayDian()
            Dim ds_paymentform As New DataSet()

            Dim clsbasictable As New BasicTables.clsBasicTable With {
                .UdlFileName = gstrBackOfficeUDLName
            }
            ds_paymentform = clsbasictable.LoadPaymentFormDian()
            SetComboBox(ds_paymentform, "Form")



        End Sub

        Private Sub SetComboBox(ByVal ds_info As DataSet, nameContain As String)
            Dim datatble As DataTable
            Dim dr As DataRow

            For Each cmb As Control In GroupBoxPayments.Controls
                If ((TypeOf cmb Is ComboBox) AndAlso cmb.Name.Contains(nameContain)) Then
                    datatble = New DataTable()
                    datatble = ds_info.Tables(0).Copy()
                    dr = datatble.NewRow()
                    dr("id") = 0
                    dr("nombre") = "Seleccione..."
                    datatble.Rows.InsertAt(dr, 0)
                    CType(cmb, ComboBox).DataSource = datatble
                    CType(cmb, ComboBox).DisplayMember = "nombre"
                    CType(cmb, ComboBox).ValueMember = "id"

                End If
            Next
        End Sub

        Friend WithEvents UscLabelCodeDian As IntegraMenuUserC.uscLabel

        Private Sub ComboBoxTypeProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxTypeProduct.SelectedIndexChanged
            For Each dr As DataRow In ds_typeproduct.Tables(0).Rows
                If (dr("id").ToString().Equals(ComboBoxTypeProduct.SelectedValue.ToString())) Then
                    UscLabelCodeDian.Text = dr("codigo").ToString()

                End If

            Next



        End Sub

        Friend WithEvents TextContingency As TextBox
        Friend WithEvents TextBoxDebit As TextBox
        Friend WithEvents TextBoxCredit As TextBox

        Private Sub TextBoxNational_TextChanged(sender As Object, e As EventArgs) Handles TextBoxNational.TextChanged
            onlyNumbers(TextBoxNational)
        End Sub

        Private Sub onlyNumbers(textComponent As TextBox)
            If (System.Text.RegularExpressions.Regex.IsMatch(textComponent.Text, "[^0-9]")) Then
                MessageBox.Show("Por favor ingrese solo numeros.")
                textComponent.Text = textComponent.Text.Remove(textComponent.Text.Length - 1)
                textComponent.SelectionStart = textComponent.Text.Length
            End If
        End Sub

        Private Sub TextContingency_TextChanged(sender As Object, e As EventArgs) Handles TextContingency.TextChanged
            onlyNumbers(TextContingency)
        End Sub

        Private Sub TextBoxDebit_TextChanged(sender As Object, e As EventArgs) Handles TextBoxDebit.TextChanged
            onlyNumbers(TextBoxDebit)
        End Sub

        Private Sub TextBoxCredit_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCredit.TextChanged
            onlyNumbers(TextBoxCredit)
        End Sub

        Friend WithEvents chkActivaContingencia As CheckBox
    End Class
End Namespace
