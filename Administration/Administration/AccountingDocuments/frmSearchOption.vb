Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports DB_Component_V2
Imports System.Configuration

Namespace Administration
    Public Class frmSearchOption
        'Inherits System.Windows.Forms.Form
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private mArrOptions As ArrayList
        Private mstrCampo As String
        Friend WithEvents grdDatos As System.Windows.Forms.DataGridView
        Private mstrXml As String
        Public Property Campo As String
            Get
                Return mstrCampo
            End Get
            Set(value As String)
                'mstrCampo = value
                'Dim menu As String
                'menu = "\trvMenu.xml"

                'If System.IO.File.Exists(Application.StartupPath + menu) Then
                '    Dim xmlDoc As XDocument = XDocument.Load(Application.StartupPath + menu)

                '    Dim e1 As XElement
                '    Try

                '        For Each e1 In xmlDoc.Root.Descendants()
                '            e1.Attribute("Hab").SetValue("False")
                '        Next
                '        For Each e1 In xmlDoc.Root.Descendants()
                '            If e1.Attribute("value").Value.ToString().Contains(mstrCampo) Then
                '                e1.Attribute("Hab").SetValue("True")
                '                If Not IsNothing(e1.Parent) Then
                '                    e1.Parent.Attribute("Hab").SetValue("True")
                '                    If Not IsNothing(e1.Parent.Parent) Then
                '                        e1.Parent.Parent.Attribute("Hab").SetValue("True")
                '                        If Not IsNothing(e1.Parent.Parent.Parent) Then
                '                            e1.Parent.Parent.Parent.Attribute("Hab").SetValue("True")
                '                            If Not IsNothing(e1.Parent.Parent.Parent.Parent) Then
                '                                e1.Parent.Parent.Parent.Parent.Attribute("Hab").SetValue("True")

                '                            End If
                '                        End If
                '                    End If
                '                End If
                '            Else
                '                e1.Attribute("Hab").SetValue("False")
                '            End If
                '        Next
                '    Catch ex As Exception

                '    End Try

                '    xmlDoc.Save(Application.StartupPath + "\trvMenuSearch.xml")

                '    Dim dsdatos As New DataSet
                '    dsdatos.ReadXml(Application.StartupPath + "\trvMenuSearch.xml")
                '    Dim dvData As New DataTable
                '    dvData = dsdatos.Tables("TreeViewNode").Select("Hab=True").CopyToDataTable()

                'End If
            End Set
        End Property

        Public Property Rutaxml As String
            Get
                Return mstrXml
            End Get
            Set(value As String)
                mstrXml = value
            End Set
        End Property
        Public Property Options As ArrayList
            Get
                Return mArrOptions
            End Get
            Set(value As ArrayList)
                mArrOptions = value
                grdDatos.DataSource = mArrOptions
            End Set
        End Property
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
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSearchOption))
            Me.grdDatos = New System.Windows.Forms.DataGridView()
            CType(Me.grdDatos, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblTituloControl
            '
            'Me.lblTituloControl.Size = New System.Drawing.Size(729, 32)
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
            'grdDatos
            '
            Me.grdDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
            Me.grdDatos.Location = New System.Drawing.Point(3, 62)
            Me.grdDatos.Name = "grdDatos"
            Me.grdDatos.Size = New System.Drawing.Size(695, 236)
            Me.grdDatos.TabIndex = 10
            '
            'frmSearchOption
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.grdDatos)
            Me.Name = "frmSearchOption"
            Me.Size = New System.Drawing.Size(729, 446)
            Me.Controls.SetChildIndex(Me.grdDatos, 0)
            CType(Me.grdDatos, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

#End Region
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 ' Buscar
                Case 5 'Nuevo
                Case 6 'Editar
                Case 7 'Grabar

                Case 10 'Salir
                    gTlbActivatedEdition()
                    gTlbActivateNavigation()
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub



    End Class
End Namespace

