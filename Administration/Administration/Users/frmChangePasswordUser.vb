Imports BackOffice.Backoffice
Imports System.Windows.Forms

Namespace Administration
    Public Class frmChangePasswordUser
        Private mintUser As String
        Private mintPass As String
        Public strUDLFile As String
        Public AppstrUDLFile As String
        Dim dsData As New DataSet
        Private Password As New Integra_Base.Integra_Base.Encriptar
        Public Property User() As String
            Get
                Return mintUser
            End Get
            Set(ByVal Value As String)
                mintUser = Value
            End Set
        End Property
        Public Property Pass() As String
            Get
                Return mintPass
            End Get
            Set(ByVal Value As String)
                mintPass = Value
            End Set
        End Property
        Public Event Desechar(ByVal TagID As Integer)

        Private Sub frmChangePasswordUser_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            Call gTlbSaveToolBarState(Me.Name)
            Dim oUser As New PUser.clsUser
            oUser.AutUDLFileName = "AutConnection.udl"
            oUser.AppUDLFileName = "Backoffice.udl"
            oUser.Login = gstrUsuario
            mintUser = gstrUsuario
            dsData = oUser.ValidateUser()
            Dim numAleatorio As New Random()
            If Not IsNothing(dsData) And dsData.Tables.Count <> 0 Then
                If dsData.Tables(0).Rows.Count = 0 Then

                Else
                    If dsData.Tables(0).Rows.Item(0).Item("Question1").ToString() = "" Then
                        Randomize()
                        oUser.SecurityQ = CInt(Int((10 * Rnd()) + 1))
                        lblQuestion1.Text = oUser.ListSecurityQuestions()
                        oUser.SecurityQ = CInt(Int((10 * Rnd()) + 10))
                        lblQuestion2.Text = oUser.ListSecurityQuestions()
                        oUser.SecurityQ = CInt(Int((10 * Rnd()) + 20))
                        lblQuestion3.Text = oUser.ListSecurityQuestions()
                    Else
                        lblQuestion1.Text = dsData.Tables(0).Rows.Item(0).Item("Question1").ToString()
                        lblQuestion2.Text = dsData.Tables(0).Rows.Item(0).Item("Question2").ToString()
                        lblQuestion3.Text = dsData.Tables(0).Rows.Item(0).Item("Question3").ToString()
                    End If

                End If
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 10 'Salir.
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Function ValidatePassword(ByVal pwd As String,
        Optional ByVal minLength As Integer = 8,
        Optional ByVal numUpper As Integer = 1,
        Optional ByVal numLower As Integer = 1,
        Optional ByVal numNumbers As Integer = 1,
        Optional ByVal numSpecial As Integer = 1) As Boolean

            Dim upper As New System.Text.RegularExpressions.Regex("[A-Z]")
            Dim lower As New System.Text.RegularExpressions.Regex("[a-z]")
            Dim number As New System.Text.RegularExpressions.Regex("[0-9]")
            Dim special As New System.Text.RegularExpressions.Regex("[^a-zA-Z0-9]")
            If Len(pwd) < minLength Then Return False
            If upper.Matches(pwd).Count < numUpper Then Return False
            If lower.Matches(pwd).Count < numLower Then Return False
            If number.Matches(pwd).Count < numNumbers Then Return False
            If special.Matches(pwd).Count < numSpecial Then Return False
            If (((upper.Matches(pwd.Substring(1, 1)).Count) + (lower.Matches(pwd.Substring(1, 1)).Count))) < 1 Then Return False
            Return True
        End Function

        Private Sub cmdok_Click_1(sender As Object, e As EventArgs) Handles cmdok.Click

            If txtPassOld.Text = "" Or txtPassNew.Text = "" Or txtPassNewC.Text = "" Or txtAnswer1.Text = "" Or txtAnswer2.Text = "" Or txtAnswer3.Text = "" Then
                MsgBox("Todos los campos son obligatorios", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If

            If Not dsData.Tables(0).Rows.Item(0).Item("Password").ToString() = Password.EncriptarSHA512(txtPassOld.Text) Then
                MsgBox("La contraseña anterior es incorrecta", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If

            If Not Password.EncriptarSHA512(txtPassNew.Text) = Password.EncriptarSHA512(txtPassNewC.Text) Then
                MsgBox("La contraseña y su confirmación no coinciden", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If

            If Password.EncriptarSHA512(txtPassNew.Text) = dsData.Tables(0).Rows.Item(0).Item("PwdOld1").ToString() Then
                MsgBox("Esta contraseña ya ha sido utilizada en las últimas 4 Contraseñas.", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If

            If Password.EncriptarSHA512(txtPassNew.Text) = dsData.Tables(0).Rows.Item(0).Item("PwdOld2").ToString() Then
                MsgBox("Esta contraseña ya ha sido utilizada en las últimas 4 Contraseñas.", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If

            If Password.EncriptarSHA512(txtPassNew.Text) = dsData.Tables(0).Rows.Item(0).Item("PwdOld3").ToString() Then
                MsgBox("Esta contraseña ya ha sido utilizada en las últimas 4 Contraseñas.", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If
            If dsData.Tables(0).Rows.Item(0).Item("Question1").ToString() <> "" Then

                If Password.EncriptarSHA512(UCase(txtAnswer1.Text)) <> dsData.Tables(0).Rows.Item(0).Item("Answer1").ToString() Then
                    MsgBox("La respuesta a la primera pregunta no es correcta", MsgBoxStyle.Exclamation, "Autenticación")
                    Exit Sub
                End If

                If Password.EncriptarSHA512(UCase(txtAnswer2.Text)) <> dsData.Tables(0).Rows.Item(0).Item("Answer2").ToString() Then
                    MsgBox("La respuesta a la segunda pregunta no es correcta", MsgBoxStyle.Exclamation, "Autenticación")
                    Exit Sub
                End If


                If Password.EncriptarSHA512(UCase(txtAnswer3.Text)) <> dsData.Tables(0).Rows.Item(0).Item("Answer3").ToString() Then
                    MsgBox("La respuesta a la tercera pregunta no es correcta", MsgBoxStyle.Exclamation, "Autenticación")
                    Exit Sub
                End If
            End If

            If Password.EncriptarSHA512(txtPassNew.Text) = Password.EncriptarSHA512(txtPassOld.Text) Then
                MsgBox("La nueva contraseña no puede ser igual a la anterior", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If

            If Not ValidatePassword(txtPassNew.Text) Then
                MsgBox("La contraseña no es segura, Recuerde que esta debe contener: " & vbNewLine &
                                  "Mínimo 8 digitos" & vbNewLine &
                                  "Letras mayusculas" & vbNewLine &
                                  "Letras minusculas" & vbNewLine &
                                  "Debe empezar por una letra" & vbNewLine &
                                  "Números" & vbNewLine &
                                  "Simbolos Especiales", MsgBoxStyle.Exclamation, "Autenticación")
                Exit Sub
            End If
            Dim objpUser As New PUser.clsUser
            Dim objUsers As New Users.clsUsers
            Dim strPassawordEncry As String
            Dim Encripta As New Integra_Base.Integra_Base.Encriptar
            Try
                'strPassawordEncry = objpUser.EncrypPwd(LTrim(Me.txtPassNewC.Text))
                strPassawordEncry = Encripta.EncriptarSHA512(LTrim(Me.txtPassNewC.Text))
                With objUsers
                    .UdlFileName = "AutConnection.udl"
                    .UdlFileNameBackOffice = "BackOffice.udl"
                    .Password = strPassawordEncry
                    .Login = mintUser
                    .FirstTime = 1
                    .Question1 = lblQuestion1.Text
                    .Question2 = lblQuestion2.Text
                    .Question3 = lblQuestion3.Text
                    .Answer1 = Encripta.EncriptarSHA512(UCase(txtAnswer1.Text))
                    .Answer2 = Encripta.EncriptarSHA512(UCase(txtAnswer2.Text))
                    .Answer3 = Encripta.EncriptarSHA512(UCase(txtAnswer3.Text))

                    If .ChangePassword = True Then
                        MsgBox("Cambio de contraseña realizado con éxito", MsgBoxStyle.Exclamation, "Cambio Contraseña")
                        Dim fileName As String
                        fileName = Application.StartupPath & "\IntegraMenu.exe Relogin"
                        Shell(fileName, vbNormalFocus)
                        Me.Finalize()
                    End If
                End With
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Cambio Contraseña")
            End Try
        End Sub

        Private Sub txtAnswer2_TextChanged(sender As Object, e As EventArgs) Handles txtAnswer2.TextChanged

        End Sub
    End Class
End Namespace
