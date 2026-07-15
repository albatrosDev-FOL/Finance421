Imports System.Windows.Forms
Imports Billing

Public Class frmEBConcept
    Private notes As clsNote
    Private noteSelect As Integer


    Public Property Notes_EB As clsNote
        Get
            Return notes
        End Get
        Set(value As clsNote)
            notes = value
        End Set
    End Property

    Public Property NoteSelectEB As Integer
        Get
            Return noteSelect
        End Get
        Set(value As Integer)
            noteSelect = value
        End Set
    End Property

    Private Sub frmEBConcept_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim ds As New DataSet

        Try

            ds = notes.LoadConcepsEBNC()


            ComboBoxEBConcepts.DisplayMember = "Description"
            ComboBoxEBConcepts.ValueMember = "ID"
            ComboBoxEBConcepts.DataSource = ds.Tables(0).DefaultView
        Catch ex As Exception

        End Try


    End Sub

    Private Sub ButtonAccept_Click(sender As Object, e As EventArgs) Handles ButtonAccept.Click

        If Not TypeOf (ComboBoxEBConcepts.SelectedValue) Is System.Data.DataRowView Then
            notes.IdType_EB = ComboBoxEBConcepts.SelectedValue

        Else
            Dim _DrvObj As DataRowView = ComboBoxEBConcepts.SelectedValue
            notes.IdType_EB = Integer.Parse(_DrvObj.Row.ItemArray(0).ToString)
        End If
        Me.Close()


    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        notes.IdType_EB = 0
        Me.Close()

    End Sub


End Class