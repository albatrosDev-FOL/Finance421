Imports System.Security.Cryptography

Namespace Integra_Base
    Public Class Encriptar
        Private patron_busqueda As String = "uvfgA\BHIJ8xbcR7Q@VXZ02Wza3Un5Llm{6MY4FTNS1GDEKkiOhoypqtjrd9CePws .!#$%/()=¿*-+|[],;:_?'¡"
        Private Patron_encripta As String = "#QV¡\XPwsa[()3K+J8|zL$l;m6,MY_*4S=1GDku-vfgABHI x%b!?cR7iZ02/WEpqtjrd9CeO:ho¿yUn5FTN.{]@'"

        Public Function EncriptarCadena(ByVal cadena As String) As String
            Dim idx As Integer
            Dim result As String = ""
            For idx = 0 To cadena.Length - 1
                result += EncriptarCaracter(cadena.Substring(idx, 1), cadena.Length, idx)
            Next
            Return result
        End Function
        Public Function EncriptarSHA512(ByVal cadena As String) As String
            Dim data(80) As Byte
            Dim enc As System.Text.Encoding = New System.Text.ASCIIEncoding
            data = enc.GetBytes(cadena)
            Dim result() As Byte
            Dim shaM As New SHA512Managed()
            result = shaM.ComputeHash(data)
            Return Convert.ToBase64String(result)
        End Function

        Public Function EncriptarSHA1(ByVal cadena As String) As String
            Dim sha As Object

            sha = New SHA1CryptoServiceProvider
            Dim bytesToHash() As Byte
            bytesToHash = System.Text.Encoding.UTF8.GetBytes(cadena)
            bytesToHash = sha.ComputeHash(bytesToHash)

            Dim encPassword As String = ""
            For Each b As Byte In bytesToHash
                encPassword += b.ToString("x2")
            Next

            Return encPassword
        End Function

        Private Function EncriptarCaracter(ByVal caracter As String, ByVal variable As Integer, ByVal a_indice As Integer) As String
            Dim caracterEncriptado As String = ""
            Dim indice As Integer
            If patron_busqueda.IndexOf(caracter) <> -1 Then
                indice = (patron_busqueda.IndexOf(caracter) + variable + a_indice) Mod patron_busqueda.Length
                Return Patron_encripta.Substring(indice, 1)
            End If
            Return caracter
        End Function

        Public Function DesEncriptarCadena(ByVal cadena As String) As String
            Dim idx As Integer
            Dim result As String = ""
            For idx = 0 To cadena.Length - 1
                result += DesEncriptarCaracter(cadena.Substring(idx, 1), cadena.Length, idx)
            Next
            Return result
        End Function

        Private Function DesEncriptarCaracter(ByVal caracter As String, ByVal variable As Integer, ByVal a_indice As Integer) As String
            Dim indice As Integer
            If Patron_encripta.IndexOf(caracter) <> -1 Then
                If (Patron_encripta.IndexOf(caracter) - variable - a_indice) > 0 Then
                    indice = (Patron_encripta.IndexOf(caracter) - variable - a_indice) Mod Patron_encripta.Length
                Else
                    indice = (patron_busqueda.Length) + ((Patron_encripta.IndexOf(caracter) - variable - a_indice) Mod Patron_encripta.Length)
                End If
                indice = indice Mod Patron_encripta.Length
                Return patron_busqueda.Substring(indice, 1)
            Else
                Return caracter
            End If
        End Function
    End Class
End Namespace
