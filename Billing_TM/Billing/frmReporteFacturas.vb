Imports AmadeusApi
Imports Products
Imports DB_Component_V2
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO ' for the StreamWriter
Imports System.Text ' for the UnicodeEncoding
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports System.Runtime.InteropServices
Imports FEEConfiguration
Imports System
Imports FeeCliente
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports WebServiceSupplierEB
Imports Billing
Imports Integra_Report.Integra_report
Imports System.Drawing
Imports BusinessUnit
Imports System.Configuration
Imports System.Text.RegularExpressions
Namespace Billing_IO
    Public Class frmReporteFacturas
        Inherits IntegraMenuUserC.ucIntegraBase

        Private Sub InitializeComponent()
            Me.grdTiquetes = New System.Windows.Forms.DataGridView()
            Me.DataGridView2 = New System.Windows.Forms.DataGridView()
            Me.Button1 = New System.Windows.Forms.Button()
            Me.btnExportar = New System.Windows.Forms.Button()
            CType(Me.grdTiquetes, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'grdTiquetes
            '
            Me.grdTiquetes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdTiquetes.Location = New System.Drawing.Point(49, 125)
            Me.grdTiquetes.Name = "grdTiquetes"
            Me.grdTiquetes.Size = New System.Drawing.Size(240, 150)
            Me.grdTiquetes.TabIndex = 0
            '
            'DataGridView2
            '
            Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.DataGridView2.Location = New System.Drawing.Point(266, 298)
            Me.DataGridView2.Name = "DataGridView2"
            Me.DataGridView2.Size = New System.Drawing.Size(86, 140)
            Me.DataGridView2.TabIndex = 1
            '
            'Button1
            '
            Me.Button1.Location = New System.Drawing.Point(494, 64)
            Me.Button1.Name = "Button1"
            Me.Button1.Size = New System.Drawing.Size(75, 23)
            Me.Button1.TabIndex = 2
            Me.Button1.Text = "Button1"
            Me.Button1.UseVisualStyleBackColor = True
            '
            'btnExportar
            '
            Me.btnExportar.Location = New System.Drawing.Point(466, 328)
            Me.btnExportar.Name = "btnExportar"
            Me.btnExportar.Size = New System.Drawing.Size(75, 23)
            Me.btnExportar.TabIndex = 3
            Me.btnExportar.Text = "Exportar"
            Me.btnExportar.UseVisualStyleBackColor = True
            '
            'frmReporteFacturas
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(904, 450)
            Me.Controls.Add(Me.btnExportar)
            Me.Controls.Add(Me.Button1)
            Me.Controls.Add(Me.DataGridView2)
            Me.Controls.Add(Me.grdTiquetes)
            Me.Name = "frmReporteFacturas"
            Me.Text = "frmReporteFacturas"
            CType(Me.grdTiquetes, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents grdTiquetes As DataGridView
        Friend WithEvents DataGridView2 As DataGridView
        Friend WithEvents Button1 As Button
        Friend WithEvents btnExportar As Button
    End Class
End Namespace