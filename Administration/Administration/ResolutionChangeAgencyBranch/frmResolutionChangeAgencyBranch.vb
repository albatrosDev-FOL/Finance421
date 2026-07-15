Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Administration

    Public Class frmResolutionChangeAgencyBranch
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        ' Creado 2013Dic27
        Private mintID As Integer
        Private mintRowCount As Integer
        Private mintTABID As Integer

        Private Sub frmResolutionChangeAgencyBranch_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)


            Call gTlbSaveToolBarState(Me.Name)

            Me.tabListDetail.Enabled = True

            Call ListTravelAgencyBranch()
            Call ListGrilla()
        End Sub

        Sub ListTravelAgencyBranch()
            Dim objTAB As New TravelAgencies.clsTravelAgencyBranches
            Dim dsTAB As New DataSet

            Try
                objTAB.UdlFileName = gstrBackOfficeUDLName
                objTAB.AgencyID = 0
                objTAB.CompanyID = 0
                objTAB.Name = ""

                dsTAB = objTAB.List()

                Me.cboTravelAgencyBranch.DataSource = Nothing
                Me.cboTravelAgencyBranch.DataSource = dsTAB.Tables(0)
                Me.cboTravelAgencyBranch.DisplayMember = "Name"
                Me.cboTravelAgencyBranch.ValueMember = "ID"
                Me.cboTravelAgencyBranch.SelectedValue = gintTravelAgencyBranchID

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTAB = Nothing
            End Try
        End Sub

        Sub ListGrilla()
            Dim objAppParamByTAB As New TravelAgencies.clsResolucionTAB
            Dim dsResolucion As New DataSet

            Try
                objAppParamByTAB.UdlFileName = gstrBackOfficeUDLName
                objAppParamByTAB.TravelAgencyBranchID = 0
                objAppParamByTAB.ParameterID = 6

                dsResolucion = objAppParamByTAB.List
                dsResolucion.Tables(0).TableName = "AppParameterByTAB"

                mintRowCount = dsResolucion.Tables(0).Rows.Count - 1


                Me.grdList.DataSource = dsResolucion.Tables(0)
                Me.grdList.TableStyles(0).MappingName = dsResolucion.Tables(0).TableName
                Me.grdList.TableStyles(0).GridColumnStyles(0).MappingName = "Name"
                Me.grdList.TableStyles(0).GridColumnStyles(0).HeaderText = "Sucursal"
                Me.grdList.TableStyles(0).GridColumnStyles(0).Width = 180
                Me.grdList.TableStyles(0).GridColumnStyles(1).MappingName = "StringValue"
                Me.grdList.TableStyles(0).GridColumnStyles(1).HeaderText = "Resolución"
                Me.grdList.TableStyles(0).GridColumnStyles(1).Width = 350
                Me.grdList.TableStyles(0).GridColumnStyles(2).MappingName = "TravelAgencyBranchId"
                Me.grdList.TableStyles(0).GridColumnStyles(2).HeaderText = "TABId"
                Me.grdList.TableStyles(0).GridColumnStyles(2).Width = 0

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAppParamByTAB = Nothing
            End Try
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.grdList)
                    Call EditItem()
                Case 1 'Anterior
                    Call gPrevItem(Me.grdList)
                    Call EditItem()
                Case 2 'Siguiente
                    Call gNextItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 3 'Ultimo
                    Call gLastItem(Me.grdList, mintRowCount)
                    Call EditItem()
                Case 4 'Buscar
                    'Call Search()
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()

                    Call gTlbDeActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.cboTravelAgencyBranch.Enabled = False
                    Me.txtResolucion.Enabled = True
                    Me.tabDetail.Enabled = True
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'DesHacer
                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.cboTravelAgencyBranch.Enabled = False
                    Me.txtResolucion.Enabled = False
                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Delete
                    Call DeleteItem()
                Case 10 'Exit
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Private Function ValidarTABExistentes() As Integer
            Dim i As Integer
            Dim dtTableGrilla As DataTable = grdList.DataSource
            Dim dtTableCbo As DataTable = cboTravelAgencyBranch.DataSource
            i = dtTableCbo.Rows.Count
            Try
                If dtTableGrilla.Rows.Count > 0 Then
                    For Each fila As DataRow In dtTableGrilla.Rows
                        For Each filaCboTAB As DataRow In dtTableCbo.Rows
                            If fila("TravelAgencyBranchId") = filaCboTAB("ID") Then
                                dtTableCbo.Rows.Remove(filaCboTAB)
                                i -= 1
                                If dtTableCbo.Rows.Count = 0 Then
                                    Exit For
                                End If
                            End If
                        Next
                        If dtTableCbo.Rows.Count = 0 Then
                            Exit For
                        End If
                    Next
                    Return i
                End If
            Catch ex As Exception

            End Try

        End Function

        Private Sub NewItem()
            If ValidarTABExistentes() > 0 Then
                Me.tabDetail.Enabled = True
                Me.tabListDetail.SelectedTab = Me.tabDetail

                Me.cboTravelAgencyBranch.Enabled = True
                Me.cboTravelAgencyBranch.SelectedIndex = -1
                Me.txtResolucion.Enabled = True
                Me.txtResolucion.Text = String.Empty
                Me.ckbNuevo.Checked = True

                Call gTlbDeActivateNavigation()

                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)

                Call gTlbSaveToolBarState(Me.Name)
            Else
                MessageBox.Show("Todas las sucursales tienen asociada una resolución.", "No se puede adicionar Resolución", MessageBoxButtons.OK)
            End If
        End Sub

        Private Sub EditItem()
            cboTravelAgencyBranch.DataSource = Nothing
            ListTravelAgencyBranch()
            Dim objAppParamByTAB As TravelAgencies.clsResolucionTAB
            objAppParamByTAB = New TravelAgencies.clsResolucionTAB

            Me.ckbNuevo.Checked = False
            mintTABID = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2)

            Try

                objAppParamByTAB.UdlFileName = gstrBackOfficeUDLName
                objAppParamByTAB.TravelAgencyBranchID = mintTABID
                objAppParamByTAB.ParameterID = 6
                objAppParamByTAB.List()

                Me.cboTravelAgencyBranch.SelectedValue = objAppParamByTAB.TravelAgencyBranchID
                Me.txtResolucion.Text = objAppParamByTAB.StringValue

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objAppParamByTAB = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Dim objAppParamByTAB As TravelAgencies.clsResolucionTAB
            objAppParamByTAB = New TravelAgencies.clsResolucionTAB

            Try
                If mValidate() = True Then
                    With objAppParamByTAB
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyBranchID = cboTravelAgencyBranch.SelectedValue
                        .ParameterID = 6
                        .StringValue = txtResolucion.Text
                        .DateValue = Now()
                        .BooleanValue = False
                        .IsNew = ckbNuevo.Checked

                        .Save()
                    End With

                    Call gTlbActivateNavigation()

                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
                    Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

                    Call gTlbSaveToolBarState(Me.Name)

                    Me.cboTravelAgencyBranch.Enabled = False
                    Me.txtResolucion.Enabled = False
                    Me.tabDetail.Enabled = False
                    Me.tabListDetail.SelectedTab = Me.tabList
                End If

                Call ListGrilla()
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                objAppParamByTAB = Nothing
            End Try
        End Sub

        Private Sub DeleteItem()
            Dim objAppParamByTAB As TravelAgencies.clsResolucionTAB
            objAppParamByTAB = New TravelAgencies.clsResolucionTAB
            Dim intError As Integer

            Try
                With objAppParamByTAB
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = Me.grdList.Item(Me.grdList.CurrentCell.RowNumber, 2)
                    .ParameterID = 6
                    intError = .Delete(gstrUsuario)

                    If intError > 0 Then
                        MessageBox.Show("No se puede eliminar la resolución de la sucursal", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        Call ListGrilla()
                    End If
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objAppParamByTAB = Nothing
            End Try
        End Sub

        Private Function mValidate() As Boolean
            mValidate = True

            If Len(Me.txtResolucion.Text) = 0 Then
                MessageBox.Show("Falta Digitar la Resolución", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If

            If Me.cboTravelAgencyBranch.SelectedIndex = -1 Then
                MessageBox.Show("Falta Seleccionar la Sucursal", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)

                mValidate = False
                Exit Function
            End If
        End Function

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            If Me.tabListDetail.SelectedTab Is Me.tabDetail Then
                If Not IsNothing(Me.grdList.DataSource) Then
                    If Me.grdList.DataSource.Rows.Count > 0 Then
                        Call EditItem()
                    End If
                End If
            End If
        End Sub
    End Class


End Namespace
