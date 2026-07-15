
Namespace Integra_Base
    Public Class GetQueueStatus

        Public Enum QueueStatusFlags 'for GetQueueStatus
            QS_KEY = &H1
            QS_MOUSEMOVE = &H2
            QS_MOUSEBUTTON = &H4
            QS_MOUSE = (QS_MOUSEMOVE Or QS_MOUSEBUTTON)
            QS_INPUT = (QS_MOUSE Or QS_KEY)
            QS_POSTMESSAGE = &H8
            QS_TIMER = &H10
            QS_PAINT = &H20
            QS_SENDMESSAGE = &H40
            QS_HOTKEY = &H80
            QS_REFRESH = (QS_HOTKEY Or QS_KEY Or QS_MOUSEBUTTON Or QS_PAINT)
            QS_ALLEVENTS = (QS_INPUT Or QS_POSTMESSAGE Or QS_TIMER Or QS_PAINT Or QS_HOTKEY)
            QS_ALLINPUT = (QS_SENDMESSAGE Or QS_PAINT Or QS_TIMER Or QS_POSTMESSAGE Or QS_MOUSEBUTTON Or QS_MOUSEMOVE Or QS_HOTKEY Or QS_KEY)
            QS_ALLPOSTMESSAGE = &H100
            QS_RAWINPUT = &H400
        End Enum
        Public Declare Function GetQueueStatus Lib "user32.dll" (flags As UInteger) As UInteger
        Public bCancel As Boolean
        Dim t As Long = Timer

        Public Function Inactividad(ByVal TimeOut_InSec As Long) As Boolean

            '    Do While bCancel = False
            If GetQueueStatus(Convert.ToUInt32(QueueStatusFlags.QS_ALLINPUT)) <> 0 Then
                t = CLng(Timer)
                Windows.Forms.Application.DoEvents()
            End If
            If Timer - t >= TimeOut_InSec Then
                MsgBox("La Aplicacion se cerro despues de " & Timer - t & " segundos inactiva")
            End If
            '    Loop
        End Function
    End Class
End Namespace
