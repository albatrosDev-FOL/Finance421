Public Class ActivitySearch


    Private mstrUdlFileName As String 'Archivo donde se encuentra la ruta de la base de datos
    Private objParameters As Collection

    Public strCodigo As String
    Public strNombre As String
    Public intIdAc As Integer
    Public OK As Boolean



    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property


    Private Sub cmdSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearch.Click

        Me.OK = False

        Dim dsActivity As DataSet

        Try

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Me.UdlFileName = "BackOffice.udl"


            'If Me.UdlFileName = "" Then
            '    Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            'End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection

            If Me.optAccount.Checked = True Then         'codigo
                AddParameter("@strBusca", DbType.String, "1", ParameterDirection.Input)
            Else
                AddParameter("@strBusca", DbType.String, "2", ParameterDirection.Input)
            End If

            AddParameter("@strString", DbType.String, Me.txtValue.Text, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_ListActividad"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                dsActivity = objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

            objDatabase = Nothing


            Me.grdListAccounts.DataSource = dsActivity.Tables(0)
            Me.grdListAccounts.TableStyles(0).MappingName = dsActivity.Tables(0).TableName
            Me.grdListAccounts.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdListAccounts.TableStyles(0).GridColumnStyles(1).MappingName = "Codigo"
            Me.grdListAccounts.TableStyles(0).GridColumnStyles(2).MappingName = "Name"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try


    End Sub


    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function

    Private Sub grdListAccounts_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdListAccounts.DoubleClick


        If Me.grdListAccounts.VisibleRowCount > 0 Then

            Me.intIdAc = Me.grdListAccounts.Item(Me.grdListAccounts.CurrentCell.RowNumber, 0)
            Me.strNombre = Me.grdListAccounts.Item(Me.grdListAccounts.CurrentCell.RowNumber, 2)
            Me.strCodigo = Me.grdListAccounts.Item(Me.grdListAccounts.CurrentCell.RowNumber, 1)
            Me.OK = True
            Me.Close()
        End If

    End Sub

   
End Class