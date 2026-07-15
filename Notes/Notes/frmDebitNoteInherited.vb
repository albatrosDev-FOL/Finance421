Imports System.Windows.Forms
Imports Notes.Notes

Public Class frmDebitNoteInherited
    Private numdoc As String
    Private nameCustomer As String
    Private idnotecredit_ As Integer
    Private numNote_ As String
    Private trvAgeid_ As Integer
    Private valueNC As String
    Private mcustomid As Integer


    Public Property NoDoc As String
        Get
            Return numdoc
        End Get
        Set(value As String)
            numdoc = value
        End Set
    End Property

    Public Property nameCust As String
        Get
            Return nameCustomer
        End Get
        Set(value As String)
            nameCustomer = value
        End Set
    End Property

    Public Property idnotecredit As Integer
        Get
            Return idnotecredit_
        End Get
        Set(value As Integer)
            idnotecredit_ = value
        End Set
    End Property

    Public Property numNote As String
        Get
            Return numNote_
        End Get
        Set(value As String)
            numNote_ = value
        End Set
    End Property

    Public Property trvAgid As Integer
        Get
            Return trvAgeid_
        End Get
        Set(value As Integer)
            trvAgeid_ = value
        End Set
    End Property

    Public Property valueNoteCredit As String
        Get
            Return valueNC
        End Get
        Set(value As String)
            valueNC = value
        End Set
    End Property

    Public Property customid As Integer
        Get
            Return mcustomid
        End Get
        Set(value As Integer)
            mcustomid = value
        End Set
    End Property

    Private Sub frmDebitNoteInherited_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim noteDebit As OtherNotesD = New OtherNotesD()
        noteDebit.AutoSize = True
        noteDebit.Tittle = "Notas Débito"
        noteDebit.IsCancelNC1 = True
        noteDebit.valNC = valueNC
        noteDebit.IdCreditNote1 = idnotecredit_
        noteDebit.tabDebitNotes.SelectedTab = noteDebit.tabDetailDebit
        noteDebit.txtIdentification.Text = numdoc ' docnumber
        noteDebit.txtIdentification.ReadOnly = True
        noteDebit.btnCustomerSearch.Enabled = False
        noteDebit.lblNameCustomer.Text = nameCustomer
        noteDebit.lblNameCustomer.Tag = customid
        noteDebit.Dock = DockStyle.Fill
        noteDebit.Mostrar = False
        Me.Controls.Add(noteDebit)




    End Sub
End Class