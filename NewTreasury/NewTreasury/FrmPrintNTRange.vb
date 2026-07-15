Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace NewTreasury
    Public Class FrmPrintNTRange
        Public minitialNumber As String
        Public mendNumber As String
        Public intTravelAgencyBranchID As Integer
        Public mOk As Boolean
        Public bPorRango As Boolean
        Private dsFormts As DataSet
        Dim oparams As Collection
        Private mIsReadOnlytxtFrom As Boolean
        Private mIsReadOnlytxtTo As Boolean

        Public Property OK As Boolean
            Get
                Return mOk
            End Get
            Set(value As Boolean)
                mOk = value
            End Set
        End Property
        Public Property IsReadOnlytxtFrom As Boolean
            Get
                Return mIsReadOnlytxtFrom
            End Get
            Set(value As Boolean)
                mIsReadOnlytxtFrom = value
                Me.txtFromNumber.ReadOnly = mIsReadOnlytxtFrom
            End Set
        End Property
        Public Property IsReadOnlytxtTo As Boolean
            Get
                Return mIsReadOnlytxtTo
            End Get
            Set(value As Boolean)
                mIsReadOnlytxtTo = value
                txttoNumber.ReadOnly = mIsReadOnlytxtTo
            End Set
        End Property

        Public Property initialNumber As String
            Get
                Return minitialNumber
            End Get
            Set(value As String)
                minitialNumber = value
            End Set
        End Property
        Public Property endNumber As String
            Get
                Return mendNumber
            End Get
            Set(value As String)
                mendNumber = value
            End Set
        End Property

        Private Sub cmdCancel_Click(sender As System.Object, e As System.EventArgs) Handles cmdCancel.Click
            Me.Close()
        End Sub

        Private Sub cmdok_Click(sender As System.Object, e As System.EventArgs) Handles cmdok.Click
            If Len(txtFromNumber.Text) > 0 And Len(txttoNumber.Text) > 0 Then
                minitialNumber = txtFromNumber.Text
                mendNumber = txttoNumber.Text
                Me.mOk = True
                Me.Hide()
            Else
                MessageBox.Show("Todos los campos son obligatorios", "Impresion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End Sub

        Private Sub FrmPrintNTRange_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
            Me.txtFromNumber.Text = Me.minitialNumber
            Me.txttoNumber.Text = Me.mendNumber
        End Sub
    End Class
End Namespace
