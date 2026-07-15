Namespace Integra_Base
    Public Class ODBCs


        Private Declare Function SQLConfigDataSource Lib "ODBCCP32.DLL" (ByVal hwndParent As Long, ByVal fRequest As Long, ByVal lpszDriver As String, ByVal lpszAttributes As String) As Long

        Public Sub A()

            Dim dl As Long                          ' Valor devuelto por la función API
            Dim sAttributes As String               ' Aributos
            Dim sDriver As String                   ' Nombre del controlador
            Dim sDescription As String              ' Descripción del DSN
            Dim sDsnName As String
            ' Nombre del DSN
            Const ODBC_ADD_SYS_DSN As Long = 4      ' Se creará un DSN de sistema
            Const vbAPINull As Long = 0&            ' Puntero NULL
            ' Establecemos los atributos necesarios
            sDsnName = "BOSREPORTS_M"
            sDescription = "Prueba del Nuevo DSN de sistema para SQL Server"
            sDriver = "SQL Server"
            ' Los pares de cadenas acabarán en valor Null
            sAttributes = "DSN=" & sDsnName & Chr(0)
            sAttributes = sAttributes & "Server=BOGDOROJAS\SQL12" & Chr(0)
            sAttributes = sAttributes & "Description=" & sDescription & Chr(0)
            sAttributes = sAttributes & "Database=Backoffice" & Chr(0)
            ' Si deseamos utilizar la autenticación de Windows NT, deberemos de
            ' especificarlo en la cadena de atributos
            sAttributes = sAttributes & "Trusted_Connection=True" & Chr(0)
            ' Creamos el nuevo origen de datos de usuario especificado.
            ' Si deseamos que aparezca el cuadro de diálogo, tendremos que
            ' especificar la propiedad «hWnd» del formulario donde se realiza
            ' la llamada a la función API.
            dl = SQLConfigDataSource(vbAPINull, ODBC_ADD_SYS_DSN, sDriver, sAttributes)
            If (dl) Then
                MsgBox("Se ha creado el DSN de sistema.")
            Else
                MsgBox("No se ha podido crear el DSN de sistema.")
            End If
        End Sub
    End Class
End Namespace

