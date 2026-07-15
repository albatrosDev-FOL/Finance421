Imports System.IO
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Imaging
Imports QRCoder
Imports System.Runtime.Serialization

Namespace Integra_Base

    Public Class QRCode

        Private invoiceNum As String = String.Empty

        Private dateInv As String = String.Empty

        Private nitFac As String = String.Empty

        Private documentNum As String = String.Empty

        Private invoiceVal As String = String.Empty

        Private taxVal As String = String.Empty

        Private otherTaxVal As String = String.Empty

        Private otherTaxesVal As String = String.Empty

        Private cufe_ As String = String.Empty

        Private _hourInv As String = String.Empty
        Private _urlqr As String = String.Empty

        Public Property InvoiceNumber As String
            Get
                Return invoiceNum
            End Get

            Set(ByVal value As String)
                invoiceNum = value
            End Set
        End Property

        Public Property DateInvoice As String
            Get
                Return dateInv
            End Get

            Set(ByVal value As String)
                dateInv = value
            End Set
        End Property

        Public Property Nit As String
            Get
                Return nitFac
            End Get

            Set(ByVal value As String)
                nitFac = value
            End Set
        End Property

        Public Property DocumentNumber As String
            Get
                Return documentNum
            End Get

            Set(ByVal value As String)
                documentNum = value
            End Set
        End Property

        Public Property InvoiceValue As String
            Get
                Return invoiceVal
            End Get

            Set(ByVal value As String)
                invoiceVal = value
            End Set
        End Property

        Public Property TaxValue As String
            Get
                Return taxVal
            End Get

            Set(ByVal value As String)
                taxVal = value
            End Set
        End Property

        Public Property OtherTaxValue As String
            Get
                Return otherTaxVal
            End Get

            Set(ByVal value As String)
                otherTaxVal = value
            End Set
        End Property

        Public Property OtherTaxesValue As String
            Get
                Return otherTaxesVal
            End Get

            Set(ByVal value As String)
                otherTaxesVal = value
            End Set
        End Property

        Public Property Cufe As String
            Get
                Return cufe_
            End Get

            Set(ByVal value As String)
                cufe_ = value
            End Set
        End Property

        Public Property HourInv As String
            Get
                Return _hourInv
            End Get
            Set(value As String)
                _hourInv = value
            End Set
        End Property

        Public Property Urlqr As String
            Get
                Return _urlqr
            End Get
            Set(value As String)
                _urlqr = value
            End Set
        End Property

        Public Function GetCodeQR() As String
            Dim bytes As Byte() = New Byte(-1) {}
            Dim content As String = ""
            Dim img As String
            img = String.Empty


            Try


                content = CreateContent()
                Dim dogen As QRCoder.QRCodeGenerator
                dogen = New QRCodeGenerator()
                Dim data As QRCodeData
                data = dogen.CreateQrCode(content, QRCodeGenerator.ECCLevel.H)
                Dim qr As New QRCoder.QRCode(data)
                Dim graphic As Bitmap
                graphic = qr.GetGraphic(5)
                graphic.Save(Application.StartupPath & "\codeQR_" & InvoiceNumber & ".png", ImageFormat.Png)
                If File.Exists(Application.StartupPath & "\codeQR_" & InvoiceNumber & ".png") Then


                    bytes = File.ReadAllBytes(Application.StartupPath & "\codeQR_" & InvoiceNumber & ".png")
                    img = Convert.ToBase64String(bytes)
                    File.Delete(Application.StartupPath & "\codeQR_" & InvoiceNumber & ".png")
                End If

            Catch ex As Exception
                Throw New Exception("Error al generar imagen QR: " + ex.Message)

            End Try


            Return img
        End Function


        Public Function GetImageCodeQR(CodeQR As String, InvoiceNumber As String, Ruta As String) As String
            Dim bytes As Byte()
            bytes = Convert.FromBase64String(CodeQR)
            If Not Directory.Exists(Ruta) Then
                Directory.CreateDirectory(Ruta)
            End If
            File.WriteAllBytes(Ruta & "\CodeQR" & InvoiceNumber & ".png", bytes)
        End Function

        Private Function CreateContent() As String
            Dim res As String = String.Empty
            res += "NumFac: " & InvoiceNumber
            res += vbLf & "FecFac: " & DateInvoice
            If HourInv.Length > 0 Then
                res += vbLf & "HorFac: " & HourInv
            End If
            res += vbLf & "NitFac: " & IIf(Nit.Length > 9, Nit.Substring(0, 9), Nit).ToString()
            res += vbLf & "DocAdq: " & DocumentNumber
            res += vbLf & "ValFac: " & InvoiceValue
            res += vbLf & "ValIva: " & TaxValue
            res += vbLf & "ValOtroImp: " & OtherTaxValue
            res += vbLf & "ValTotFac: " & OtherTaxesValue
            If _urlqr.Length > 0 Then
                res += vbLf & "CUFE: " & _urlqr & Cufe
            Else
                res += vbLf & "CUFE: " & Cufe
            End If

            Return res
        End Function
    End Class
End Namespace
