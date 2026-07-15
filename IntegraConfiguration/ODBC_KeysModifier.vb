Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports Microsoft.Win32
Imports System.Security.Permissions

Namespace IntegraConfiguration

    Public Class ODBC_KeysModifier
        Private Shared oKeyUser As RegistryKey
        Private Shared oKeyMachine As RegistryKey
        Shared _key As String
        Shared _value As Object

        Private Shared Property Key As String
            Get
                Return _key
            End Get
            Set(value As String)
                _key = value
            End Set
        End Property

        Private Shared Property Value As Object
            Get
                Return _value
            End Get
            Set(value As Object)
                _value = value
            End Set
        End Property

        Public Shared Sub CreateKeyCurrentUser(ByVal key As String, ByVal Servervalue As Object, ByVal userValue As Object, ByVal PassValue As Object)
            oKeyUser = Registry.CurrentUser.OpenSubKey("Software\ODBC\ODBC.INI\", True).CreateSubKey(key)
            oKeyUser.SetValue("Server", Servervalue)
            oKeyUser.SetValue("Driver", "C:\Windows\system32\SQLSRV32.dll")
            oKeyUser.SetValue("Database", "Backoffice")
            oKeyUser.SetValue("LastUser", userValue)
            oKeyUser.SetValue("Pass", PassValue)
            oKeyUser.Close()

            oKeyUser = Registry.CurrentUser.OpenSubKey("Software\ODBC\ODBC.INI\ODBC Data Sources", True)
            oKeyUser.SetValue(key, "SQL SERVER")
        End Sub

        Public Shared Sub CreateKeyLocalMachine(ByVal key As String, ByVal Servervalue As Object, ByVal userValue As Object, ByVal PassValue As Object)
            Dim oKeyMachineSistemType As RegistryKey

            If Environment.Is64BitOperatingSystem Then
                oKeyMachineSistemType = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
            Else
                oKeyMachineSistemType = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32)
            End If

            oKeyMachine = oKeyMachineSistemType.CreateSubKey("SOFTWARE\ODBC\ODBC.INI\" + key, RegistryKeyPermissionCheck.ReadWriteSubTree)
            oKeyMachine.SetValue("Server", Servervalue)
            oKeyMachine.SetValue("Driver", "C:\Windows\system32\SQLSRV32.dll")
            oKeyMachine.SetValue("Database", "Backoffice")
            oKeyMachine.SetValue("LastUser", userValue)
            oKeyMachine.SetValue("Pass", PassValue)
            oKeyMachine.Close()

            oKeyMachine = oKeyMachineSistemType.OpenSubKey("Software\ODBC\ODBC.INI\ODBC Data Sources", True)
            oKeyMachine.SetValue(key, "SQL SERVER")
        End Sub

        Public Shared Sub DeleteKeyCurrentUser(ByVal key As String)
            'Registry.CurrentUser.DeleteSubKey(key);     //Por si necesitamos borrar una       
        End Sub

        Public Shared Sub EditKeyCurrentUser(ByVal key As String, ByVal Servervalue As Object, ByVal userValue As Object, ByVal PassValue As Object)
            Dim existsCurrent As Boolean
            existsCurrent = False
            Dim existsLocalMachine As Boolean
            existsLocalMachine = False
            Dim keyCurrent As String = String.Empty
            Dim keyLocal As String = String.Empty

            For Each KeyItem As String In Registry.CurrentUser.OpenSubKey("SOFTWARE\ODBC\ODBC.INI\").GetSubKeyNames.ToList()
                If KeyItem.ToUpper = key.ToUpper Then
                    existsCurrent = True
                    keyCurrent = KeyItem
                    Exit For
                End If
            Next

            For Each KeyItem As String In Registry.LocalMachine.OpenSubKey("SOFTWARE").OpenSubKey("ODBC").OpenSubKey("ODBC.INI").GetSubKeyNames.ToList()
                If KeyItem.ToUpper = key.ToUpper Then
                    existsLocalMachine = True
                    keyLocal = KeyItem
                    Exit For
                End If
            Next

            If Not existsCurrent Then
                CreateKeyCurrentUser(key, Servervalue, userValue, PassValue)
            Else
                oKeyUser = Registry.CurrentUser.OpenSubKey("Software\ODBC\ODBC.INI\" + IIf(String.IsNullOrEmpty(keyCurrent), key, keyCurrent), True)
                oKeyUser.SetValue("Server", Servervalue)
                oKeyUser.SetValue("Driver", "C:\Windows\system32\SQLSRV32.dll")
                oKeyUser.SetValue("Database", "Backoffice")
                oKeyUser.SetValue("LastUser", userValue)
                oKeyUser.SetValue("Pass", PassValue)
                oKeyUser.Close()
            End If

            If Not existsLocalMachine Then
                CreateKeyLocalMachine(key, Servervalue, userValue, PassValue)
            Else
                oKeyMachine = Registry.LocalMachine.OpenSubKey("Software\ODBC\ODBC.INI\" + IIf(String.IsNullOrEmpty(keyLocal), key, keyLocal), True)
                oKeyMachine.SetValue("Server", Servervalue)
                oKeyMachine.SetValue("Driver", "C:\Windows\system32\SQLSRV32.dll")
                oKeyMachine.SetValue("Database", "Backoffice")
                oKeyMachine.SetValue("LastUser", userValue)
                oKeyMachine.SetValue("Pass", PassValue)
                oKeyMachine.Close()
            End If

        End Sub
    End Class
End Namespace

