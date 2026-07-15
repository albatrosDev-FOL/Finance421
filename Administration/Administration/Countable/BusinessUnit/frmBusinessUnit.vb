Imports System.Windows.Forms
Imports BackOffice.Backoffice
Imports BusinessUnit
Namespace Administration
    Public Class frmBusinessUnit
        Inherits IntegraMenuUserC.ucIntegraBase

        Public Event Desechar(ByVal TagID As Integer)
        Private mintID As Integer
        Private mintRowCount As Integer
        Private mblnEdit As Boolean
        Private CostCenter As DataTable
        Private CostCenter1 As DataTable
        Private TravelAgencyBranches As DataTable
        Private TravelAgencyBranches1 As DataTable


#Region "Event Handling"

        Private Sub frmBusinessUnit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbSaveToolBarState(Me.Name)

            CostCenter = New DataTable
            CostCenter.Columns.Add("BusinessUnitId", System.Type.GetType("System.Int32"))
            CostCenter.Columns.Add("CostCenterID", System.Type.GetType("System.Int32"))
            CostCenter.Columns.Add("BusinessUnitCostCenterName", System.Type.GetType("System.String"))
            TravelAgencyBranches = New DataTable
            TravelAgencyBranches.Columns.Add("BusinessUnitId", System.Type.GetType("System.Int32"))
            TravelAgencyBranches.Columns.Add("TravelAgencyBranchesId", System.Type.GetType("System.Int32"))
            TravelAgencyBranches.Columns.Add("TravelAgencyBranchesName", System.Type.GetType("System.String"))

            CostCenter1 = New DataTable
            CostCenter1.Columns.Add("CostCenterID", System.Type.GetType("System.Int32"))
            CostCenter1.Columns.Add("BusinessUnitCostCenterName", System.Type.GetType("System.String"))
            TravelAgencyBranches1 = New DataTable
            TravelAgencyBranches1.Columns.Add("TravelAgencyBranchesId", System.Type.GetType("System.Int32"))
            TravelAgencyBranches1.Columns.Add("TravelAgencyBranchesName", System.Type.GetType("System.String"))

            Me.ListGrilla()
            Me.NoEdition()

        End Sub

        Private Sub tabListDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.Click

            If Me.tabListDetail.SelectedTab.Name = "tabDetail" Then
                If Me.grdList.VisibleRowCount > 0 Then
                    Me.LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
                End If
                If mintID > 0 Then
                    Me.NoEdition()
                End If
            Else
                Me.ListGrilla()
            End If

        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                Case 4 ' Buscar
                'Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    mblnEdit = True

                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Borrar
                    Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Sub cmdAddCC_Click(sender As Object, e As EventArgs) Handles cmdAddCC.Click

            If Me.lstCCosto1.Items.Count > 0 And Me.lstCCosto1.SelectedValue > 0 Then

                Dim foundRows As DataRow()
                Dim strS As String
                strS = "CostCenterID = " & Me.lstCCosto1.SelectedValue
                foundRows = CostCenter1.Select(strS)
                CostCenter.ImportRow(foundRows(0))
                CostCenter1.Rows.Remove(foundRows(0))

            End If

        End Sub

        Private Sub cmdAllCC_Click(sender As Object, e As EventArgs) Handles cmdAllCC.Click

            If Me.lstCCosto1.Items.Count > 0 Then

                Dim foundRows As DataRow()
                foundRows = CostCenter1.Select()

                Dim i As New Integer
                For i = 0 To foundRows.GetLength(0) - 1
                    CostCenter.ImportRow(foundRows(i))
                Next

                CostCenter1.Rows.Clear()

            End If

        End Sub

        Private Sub cmdDeleteCC_Click(sender As Object, e As EventArgs) Handles cmdDeleteCC.Click

            If Me.lstCCosto.Items.Count > 0 And Me.lstCCosto.SelectedValue > 0 Then

                Dim foundRows As DataRow()
                Dim strS As String
                strS = "CostCenterID = " & Me.lstCCosto.SelectedValue
                foundRows = CostCenter.Select(strS)
                CostCenter1.ImportRow(foundRows(0))
                CostCenter.Rows.Remove(foundRows(0))

            End If

        End Sub

        Private Sub cmdDeleteAllCC_Click(sender As Object, e As EventArgs) Handles cmdDeleteAllCC.Click

            ' Dim intIndex As Integer
            If Me.lstCCosto.Items.Count > 0 Then

                Dim foundRows As DataRow()
                foundRows = CostCenter.Select()

                Dim i As New Integer
                For i = 0 To foundRows.GetLength(0) - 1
                    CostCenter1.ImportRow(foundRows(i))
                Next

                CostCenter.Rows.Clear()

            End If

        End Sub

        Private Sub cmdDeleteTravelAgencyBranch_Click(sender As Object, e As EventArgs) Handles cmdDeleteTravelAgencyBranch.Click

            If Me.lstTravelAgencyBranches.Items.Count > 0 And Me.lstTravelAgencyBranches.SelectedValue > 0 Then

                Dim foundRows As DataRow()
                Dim strS As String
                strS = "TravelAgencyBranchesId = " & Me.lstTravelAgencyBranches.SelectedValue
                foundRows = TravelAgencyBranches.Select(strS)
                TravelAgencyBranches1.ImportRow(foundRows(0))
                TravelAgencyBranches.Rows.Remove(foundRows(0))

            End If

        End Sub

        Private Sub cmdDeleteAllTravelAgencyBranches_Click(sender As Object, e As EventArgs) Handles cmdDeleteAllTravelAgencyBranches.Click

            If Me.lstTravelAgencyBranches.Items.Count > 0 Then

                Dim foundRows As DataRow()
                foundRows = TravelAgencyBranches.Select()
                Dim i As New Integer
                For i = 0 To foundRows.GetLength(0) - 1
                    TravelAgencyBranches1.ImportRow(foundRows(i))
                Next
                TravelAgencyBranches.Rows.Clear()

            End If

        End Sub

        Private Sub cmdAddTravelAgencyBranch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddTravelAgencyBranch.Click

            If Me.lstTravelAgencyBranches1.Items.Count > 0 And Me.lstTravelAgencyBranches1.SelectedValue > 0 Then

                Dim foundRows As DataRow()
                Dim strS As String
                strS = "TravelAgencyBranchesId = " & Me.lstTravelAgencyBranches1.SelectedValue
                foundRows = TravelAgencyBranches1.Select(strS)
                TravelAgencyBranches.ImportRow(foundRows(0))
                TravelAgencyBranches1.Rows.Remove(foundRows(0))

            End If

        End Sub

        Private Sub cmdAllTravelAgencyBranches_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAllTravelAgencyBranches.Click

            'Dim intIndex As Integer
            If Me.lstTravelAgencyBranches1.Items.Count > 0 Then

                Dim foundRows As DataRow()
                foundRows = TravelAgencyBranches1.Select()

                Dim i As New Integer
                For i = 0 To foundRows.GetLength(0) - 1
                    TravelAgencyBranches.ImportRow(foundRows(i))
                Next

                TravelAgencyBranches1.Rows.Clear()

            End If

        End Sub

#End Region

#Region "Methods"

        Private Sub ListGrilla()

            Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit
            Dim dsBusinessUnit As New DataSet

            Try
                objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
                dsBusinessUnit = objBusinessUnit.List
                mintRowCount = dsBusinessUnit.Tables(0).Rows.Count - 1

                Me.grdList.DataSource = dsBusinessUnit.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsBusinessUnit.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "Code"
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "UnitName"
                Me.grdList.TableStyles(0).GridColumnStyles(3).MappingName = "BranchName"
                Me.grdList.TableStyles(0).GridColumnStyles(4).MappingName = "CostCenterName"
                Me.grdList.TableStyles(0).GridColumnStyles(5).MappingName = "TravelAgencyBranchesId"
                Me.grdList.TableStyles(0).GridColumnStyles(6).MappingName = "CostCenterID"

                If mintRowCount > 0 Then
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                End If

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBusinessUnit = Nothing
            End Try
        End Sub

        Function EditItem()

            Call LoadDetail(CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer))
            Me.mintID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)
            Me.Edition()

        End Function

        Private Sub NewItem()

            Me.tabDetail.Enabled = True
            Call LoadDetail(0)
            Me.mintID = 0
            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.Edition()
            Me.txtCode.Focus()

            Call gTlbDeActivateNavigation()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

        End Sub

        Function ValCCIngreso() As Integer

            Dim foundRows As DataRow()
            foundRows = CostCenter.Select("Tipo = 1")
            Return foundRows.GetLength(0)

        End Function

        Function SaveItem() As Boolean

            Dim cantiI As Integer
            cantiI = ValCCIngreso()
            If cantiI = 0 Then
                MessageBox.Show("Falta Centro de Costo de Ingresos", "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf cantiI > 1 Then
                MessageBox.Show("Tiene mas de un Centro de Costo de Ingresos", "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            If Me.txtCode.Text.Length > 0 And Me.txtName.Text.Length > 0 And Me.lstTravelAgencyBranches.Items.Count > 0 And Me.lstCCosto.Items.Count > 0 And cantiI = 1 Then

                Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit

                objBusinessUnit.ID = mintID
                objBusinessUnit.Code = Me.txtCode.Text
                objBusinessUnit.Name = Me.txtName.Text
                objBusinessUnit.TravelAgencyBranches = TravelAgencyBranches
                objBusinessUnit.CostCenter = CostCenter
                objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
                objBusinessUnit.Usuario = gstrUsuario

                If objBusinessUnit.Save Then
                    MessageBox.Show("La unidad de negocio se guardó correctamente",
                    "Administración", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.ListGrilla()
                    Call gTlbActivateNavigation()
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbSaveToolBarState(Me.Name)
                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Else
                    MessageBox.Show("No se pudo guardar, reintente",
                    "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Else
                If cantiI = 1 Then
                    MessageBox.Show("Faltan datos", "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

        End Function

        Private Sub LoadDetail(intIDb As Integer)

            Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit
            mintID = intIDb           ' CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Try
                objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
                objBusinessUnit.ID = mintID

                With objBusinessUnit

                    .Load()
                    If .CostCenter IsNot Nothing Then
                        CostCenter = .CostCenter
                    End If
                    If .CostCenter1 IsNot Nothing Then
                        CostCenter1 = .CostCenter1
                    End If
                    If .TravelAgencyBranches IsNot Nothing Then
                        TravelAgencyBranches = .TravelAgencyBranches
                    End If
                    If .TravelAgencyBranches1 IsNot Nothing Then
                        TravelAgencyBranches1 = .TravelAgencyBranches1
                    End If

                    Me.txtCode.Text = .Code
                    Me.txtName.Text = .Name

                    Me.lstCCosto1.DataSource = Nothing
                    Me.lstCCosto1.Items.Clear()
                    Me.lstCCosto.DataSource = Nothing
                    Me.lstCCosto.Items.Clear()
                    Me.lstTravelAgencyBranches1.DataSource = Nothing
                    Me.lstTravelAgencyBranches1.Items.Clear()
                    Me.lstTravelAgencyBranches.DataSource = Nothing
                    Me.lstTravelAgencyBranches.Items.Clear()

                    Me.lstCCosto.DataSource = CostCenter
                    Me.lstCCosto.ValueMember = "CostCenterID"
                    Me.lstCCosto.DisplayMember = "BusinessUnitCostCenterName"

                    Me.lstCCosto1.DataSource = CostCenter1
                    Me.lstCCosto1.ValueMember = "CostCenterID"
                    Me.lstCCosto1.DisplayMember = "BusinessUnitCostCenterName"

                    Me.lstTravelAgencyBranches.DataSource = TravelAgencyBranches
                    Me.lstTravelAgencyBranches.ValueMember = "TravelAgencyBranchesId"
                    Me.lstTravelAgencyBranches.DisplayMember = "TravelAgencyBranchesName"

                    Me.lstTravelAgencyBranches1.DataSource = TravelAgencyBranches1
                    Me.lstTravelAgencyBranches1.ValueMember = "TravelAgencyBranchesId"
                    Me.lstTravelAgencyBranches1.DisplayMember = "TravelAgencyBranchesName"

                End With

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBusinessUnit = Nothing
            End Try

        End Sub

        Private Sub NoEdition()

            Me.txtCode.Enabled = False
            Me.txtName.Enabled = False
            Me.lstCCosto.Enabled = False
            Me.lstCCosto1.Enabled = False
            Me.lstTravelAgencyBranches.Enabled = False
            Me.lstTravelAgencyBranches1.Enabled = False
            Me.cmdAddCC.Enabled = False
            Me.cmdAllCC.Enabled = False
            Me.cmdDeleteCC.Enabled = False
            Me.cmdDeleteAllCC.Enabled = False
            Me.cmdAddTravelAgencyBranch.Enabled = False
            Me.cmdAllTravelAgencyBranches.Enabled = False
            Me.cmdDeleteTravelAgencyBranch.Enabled = False
            Me.cmdDeleteAllTravelAgencyBranches.Enabled = False

        End Sub

        Private Sub Edition()

            Me.txtCode.Enabled = True
            Me.txtName.Enabled = True
            Me.lstCCosto.Enabled = True
            Me.lstCCosto1.Enabled = True
            Me.lstTravelAgencyBranches.Enabled = True
            Me.lstTravelAgencyBranches1.Enabled = True
            Me.cmdAddCC.Enabled = True
            Me.cmdAllCC.Enabled = True
            Me.cmdDeleteCC.Enabled = True
            Me.cmdDeleteAllCC.Enabled = True
            Me.cmdAddTravelAgencyBranch.Enabled = True
            Me.cmdAllTravelAgencyBranches.Enabled = True
            Me.cmdDeleteTravelAgencyBranch.Enabled = True
            Me.cmdDeleteAllTravelAgencyBranches.Enabled = True

        End Sub

        Function DeleteItem()

            Me.mintID = CType(grdList.Item(grdList.CurrentCell.RowNumber, 0), Integer)

            Dim objBusinessUnit As New BusinessUnit.BusinessUnit.clsBusinessUnit
            objBusinessUnit.UdlFileName = gstrBackOfficeUDLName
            objBusinessUnit.ID = Me.mintID
            objBusinessUnit.Usuario = gstrUsuario

            If objBusinessUnit.Delete Then

                MessageBox.Show("La unidad de negocio fué borrada exitosamente",
                   "Administración", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Me.NoEdition()
                Me.ListGrilla()
            Else
                MessageBox.Show("No se pudo borrar, esta unidad de negocio tiene datos asociados",
                   "Administración", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        End Function

        Private Sub mListTravelAgencyBranches()
            Dim objTravelAgencyBranches As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTravelAgencyBranches As DataSet
            Dim intIndex As Integer

            Try
                objTravelAgencyBranches.UdlFileName = gstrBackOfficeUDLName
                objTravelAgencyBranches.AgencyID = gintTravelAgencyID
                objTravelAgencyBranches.CompanyID = 0
                objTravelAgencyBranches.Name = ""
                dsTravelAgencyBranches = objTravelAgencyBranches.List

                Me.lstTravelAgencyBranches1.DataSource = Nothing
                Me.lstTravelAgencyBranches1.Items.Clear()

                For intIndex = 0 To dsTravelAgencyBranches.Tables(0).Rows.Count - 1
                    Me.lstTravelAgencyBranches1.Items.Add(CType(dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("ID"), String) & Space(3) & dsTravelAgencyBranches.Tables(0).Rows(intIndex).Item("Name"))
                Next

            Catch ex As Exception
                Dim exe As New IntegraExceptions.clsException
                exe.SaveException(ex.Message.ToString, ex.StackTrace.ToString, System.Reflection.MethodInfo.GetCurrentMethod.Name, "", ex.Source.ToString)
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTravelAgencyBranches = Nothing
            End Try
        End Sub

#End Region

    End Class
End Namespace
