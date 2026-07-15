Imports System
Imports System.IO

Public Class clsExcel

#Region "Variables"

    Private dsRegistry As DataSet
    Private strArchi As String

#End Region

#Region "Propertys"

    Public Property Registry() As DataSet
        Get
            Return dsRegistry
        End Get
        Set(ByVal Value As DataSet)
            dsRegistry = Value
        End Set
    End Property

    Public Property Archi() As String
        Get
            Return strArchi
        End Get
        Set(ByVal Value As String)
            strArchi = Value
        End Set
    End Property


#End Region

#Region "Methods"

    Public Function GenExcel() As Boolean

        'Dim oExcel As New Microsoft.Office.Interop.Excel.Application
        'oExcel.Workbooks.Add()
        'oExcel.Workbooks(0).Worksheets.Add()
        'Dim oBook As Microsoft.Office.Interop.Excel.Workbook
        'Dim oSheet As Microsoft.Office.Interop.Excel.Worksheet
        'oBook = oExcel.Workbooks(0)
        'oSheet = oBook.Worksheets(0)

        Dim dsExcel As DataSet
        dsExcel = Me.dsRegistry

        Try

            Dim oExcel As Object
            Dim oBook As Object
            Dim oSheet As Object
            Dim oSheet2 As Object

            oExcel = CreateObject("Excel.Application")
            oBook = oExcel.Workbooks.Add
            oSheet = oBook.Worksheets(1)

            Dim intReg As Integer
            intReg = 1
            Dim row As DataRow
            For Each row In dsExcel.Tables(0).Rows

                oSheet.Range("A" & Trim(Str(intReg))).Value = row.Item("nombre")
                oSheet.Range("B" & Trim(Str(intReg))).Value = row.Item("apellido")
                oSheet.Range("C" & Trim(Str(intReg))).Value = row.Item("fecha")
                oSheet.Range("D" & Trim(Str(intReg))).Value = row.Item("fSalida")
                oSheet.Range("E" & Trim(Str(intReg))).Value = row.Item("fLlegada")
                oSheet.Range("F" & Trim(Str(intReg))).Value = row.Item("cencosto")
                oSheet.Range("G" & Trim(Str(intReg))).Value = row.Item("oServicio")
                oSheet.Range("H" & Trim(Str(intReg))).Value = row.Item("trayecto")
                oSheet.Range("I" & Trim(Str(intReg))).Value = row.Item("aerolinea")
                oSheet.Range("J" & Trim(Str(intReg))).Value = row.Item("tkt")
                oSheet.Range("K" & Trim(Str(intReg))).Value = row.Item("clase")
                oSheet.Range("M" & Trim(Str(intReg))).Value = row.Item("factura")
                oSheet.Range("N" & Trim(Str(intReg))).Value = row.Item("fechaFactura")
                oSheet.Range("O" & Trim(Str(intReg))).Value = row.Item("tarifa")
                oSheet.Range("P" & Trim(Str(intReg))).Value = row.Item("iva")
                oSheet.Range("Q" & Trim(Str(intReg))).Value = row.Item("tasa")
                oSheet.Range("R" & Trim(Str(intReg))).Value = row.Item("otros")
                oSheet.Range("S" & Trim(Str(intReg))).Value = row.Item("descuento")
                oSheet.Range("T" & Trim(Str(intReg))).Value = row.Item("total")
                oSheet.Range("U" & Trim(Str(intReg))).Value = row.Item("tarifaPlena")
                oSheet.Range("V" & Trim(Str(intReg))).Value = row.Item("ahorroTarifa")
                oSheet.Range("W" & Trim(Str(intReg))).Value = row.Item("ahorro")
                oSheet.Range("X" & Trim(Str(intReg))).Value = row.Item("revisado")
                intReg += 1

            Next

            oSheet2 = oBook.Worksheets(2)
            intReg = 1
            Dim row1 As DataRow
            For Each row1 In dsExcel.Tables(1).Rows

                oSheet2.Range("A" & Trim(Str(intReg))).Value = row1.Item("voucher")
                oSheet2.Range("B" & Trim(Str(intReg))).Value = row1.Item("nombre")
                oSheet2.Range("C" & Trim(Str(intReg))).Value = row1.Item("fechaIngreso")
                oSheet2.Range("D" & Trim(Str(intReg))).Value = row1.Item("fechaSalida")
                oSheet2.Range("E" & Trim(Str(intReg))).Value = row1.Item("cencosto")
                oSheet2.Range("F" & Trim(Str(intReg))).Value = row1.Item("oServicio")
                oSheet2.Range("G" & Trim(Str(intReg))).Value = row1.Item("hotel")
                oSheet2.Range("H" & Trim(Str(intReg))).Value = row1.Item("noches")
                oSheet2.Range("I" & Trim(Str(intReg))).Value = row1.Item("ciudad")
                oSheet2.Range("J" & Trim(Str(intReg))).Value = row1.Item("factura")
                oSheet2.Range("K" & Trim(Str(intReg))).Value = row1.Item("fechaFactura")
                oSheet2.Range("M" & Trim(Str(intReg))).Value = row1.Item("tarifa")
                oSheet2.Range("N" & Trim(Str(intReg))).Value = row.Item("iva")
                oSheet2.Range("O" & Trim(Str(intReg))).Value = row.Item("seguro")
                oSheet2.Range("P" & Trim(Str(intReg))).Value = row.Item("ivaSeguro")
                oSheet2.Range("Q" & Trim(Str(intReg))).Value = row.Item("alimentacion")
                oSheet2.Range("R" & Trim(Str(intReg))).Value = row.Item("ivaAlimentacion")
                oSheet2.Range("S" & Trim(Str(intReg))).Value = row.Item("impuestos")
                oSheet2.Range("T" & Trim(Str(intReg))).Value = row.Item("descuento")
                oSheet2.Range("U" & Trim(Str(intReg))).Value = row.Item("total")
                intReg += 1

            Next

            oBook.SaveAs(Me.strArchi)

            oSheet = Nothing
            oSheet2 = Nothing
            oBook = Nothing
            oExcel.Quit()
            oExcel = Nothing

            Return True

        Catch ex As Exception

            Dim sw As StreamWriter = New StreamWriter(Me.strArchi)

            Dim row As DataRow
            For Each row In dsExcel.Tables(0).Rows

                sw.WriteLine(row.Item("nombre") & vbTab & _
                    row.Item("apellido") & vbTab & _
                    row.Item("fecha") & vbTab & _
                    row.Item("fSalida") & vbTab & _
                    row.Item("fLlegada") & vbTab & _
                    row.Item("cencosto") & vbTab & _
                    row.Item("oServicio") & vbTab & _
                    row.Item("trayecto") & vbTab & _
                    row.Item("aerolinea") & vbTab & _
                    row.Item("tkt") & vbTab & _
                    row.Item("clase") & vbTab & _
                    row.Item("factura") & vbTab & _
                    row.Item("fechaFactura") & vbTab & _
                    row.Item("tarifa") & vbTab & _
                    row.Item("iva") & vbTab & _
                    row.Item("tasa") & vbTab & _
                    row.Item("otros") & vbTab & _
                    row.Item("descuento") & vbTab & _
                    row.Item("total") & vbTab & _
                    row.Item("tarifaPlena") & vbTab & _
                    row.Item("ahorroTarifa") & vbTab & _
                    row.Item("ahorro") & vbTab & _
                    row.Item("revisado"))

            Next

            sw.Close()

            Dim sw1 As StreamWriter = New StreamWriter(Left(Me.strArchi, Me.strArchi.Length - 4) & "C.xls")

            Dim row1 As DataRow
            For Each row1 In dsExcel.Tables(1).Rows

                sw1.WriteLine(row1.Item("voucher") & vbTab & _
                    row1.Item("nombre") & vbTab & _
                    row1.Item("fechaIngreso") & vbTab & _
                    row1.Item("fechaSalida") & vbTab & _
                    row1.Item("cencosto") & vbTab & _
                    row1.Item("oServicio") & vbTab & _
                    row1.Item("hotel") & vbTab & _
                    row1.Item("noches") & vbTab & _
                    row1.Item("ciudad") & vbTab & _
                    row1.Item("factura") & vbTab & _
                    row1.Item("fechaFactura") & vbTab & _
                    row1.Item("tarifa") & vbTab & _
                    row1.Item("iva") & vbTab & _
                    row1.Item("seguro") & vbTab & _
                    row1.Item("ivaSeguro") & vbTab & _
                    row1.Item("alimentacion") & vbTab & _
                    row1.Item("ivaAlimentacion") & vbTab & _
                    row1.Item("impuestos") & vbTab & _
                    row1.Item("total"))

            Next

            sw1.Close()
            Return True

            'Throw New System.Exception(ex.Message)

        End Try


    End Function

#End Region


End Class
