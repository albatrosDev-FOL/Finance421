Namespace Integra_Base
Public Class VerificationDigit
    Public Function calculateVD(ByVal Nit As String) As String
            Dim Temp As String
            Dim Contador As Integer
            Dim Residuo As Integer
            Dim Acumulador As Integer
            Dim Vector As Integer() = New Integer(14) {}
            Vector(0) = 3
            Vector(1) = 7
            Vector(2) = 13
            Vector(3) = 17
            Vector(4) = 19
            Vector(5) = 23
            Vector(6) = 29
            Vector(7) = 37
            Vector(8) = 41
            Vector(9) = 43
            Vector(10) = 47
            Vector(11) = 53
            Vector(12) = 59
            Vector(13) = 67
            Vector(14) = 71
            Acumulador = 0
            Residuo = 0
            For Contador = 0 To Nit.Length - 1
                Temp = Nit((Nit.Length - 1) - Contador).ToString()
                Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector(Contador))
            Next

            Residuo = Acumulador Mod 11
            If Residuo > 1 Then Return Convert.ToString(11 - Residuo)
            Return Residuo.ToString()
        End Function
End Class

End Namespace
