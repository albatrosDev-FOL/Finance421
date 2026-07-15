Imports System.Windows.Forms

Public Class DAL

    Private cmd As System.Data.SqlClient.SqlCommand
    Private scripts As String = Application.StartupPath & "\SP\"
    Private strSQl As String
    Private sr As System.IO.StreamReader

    Public Sub ExecQuery(ByVal con As SqlClient.SqlConnection, ByVal trx As SqlClient.SqlTransaction, ByVal scriptName As String, ByRef arrScr As ArrayList)
        Try
            arrScr.Add(scriptName)
            sr = System.IO.File.OpenText(scripts & scriptName)
            strSQl = sr.ReadToEnd()
            sr.Close()
            cmd = New System.Data.SqlClient.SqlCommand(strSQl, con, trx)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception
        End Try
    End Sub

    Public Sub ExecObject(ByVal con As SqlClient.SqlConnection, ByVal trx As SqlClient.SqlTransaction, ByVal objName As String, ByVal objType As String, ByVal fileName As String, ByRef arrScr As ArrayList)
        Try
            arrScr.Add(fileName)

            strSQl = "IF  EXISTS (SELECT object_id FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[" & objName & "]') AND type in (N'" + objType + "'))"
            Select Case (objType)
                Case "P"
                    strSQl += "DROP PROCEDURE [dbo].[" & objName & "]"
                Case "U"
                    strSQl += "DROP TABLE [dbo].[" & objName & "]"
                Case "V"
                    strSQl += "DROP VIEW [dbo].[" & objName & "]"
            End Select

            cmd = New System.Data.SqlClient.SqlCommand(strSQl, con, trx)
            cmd.ExecuteNonQuery()

            sr = System.IO.File.OpenText(scripts & fileName)
            cmd = New System.Data.SqlClient.SqlCommand(sr.ReadToEnd(), con, trx)
            cmd.ExecuteNonQuery()
            sr.Close()
        Catch ex As Exception
            Throw New Exception
        End Try
    End Sub

End Class
