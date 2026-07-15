Public Class clsCreateDataset
    Public Function SettlementsDataset() As DataSet
        Dim mdsSettlements As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        mdsSettlements = New DataSet

        dtDataTable = New DataTable("Settlements")

        dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CompanyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Month", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Year", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountClass", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGroup", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGreater", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AuxiliarAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CenterCostID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)



        dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Value", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Credit", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Debit", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Closed", System.Type.GetType("System.Boolean"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TransactionID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsSettlements.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return mdsSettlements

    End Function

    Public Function CxpProductsDataset() As DataSet
        Dim mdsSettlements As DataSet
        Dim dtDataTable As DataTable
        Dim dcDataColumn As DataColumn

        mdsSettlements = New DataSet

        dtDataTable = New DataTable("Settlements")

        dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CompanyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Date", System.Type.GetType("System.DateTime"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Month", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Year", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountClass", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGroup", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AccountGreater", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("SubAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("AuxiliarAccount", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("CenterCostID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Value", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Detail", System.Type.GetType("System.String"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("Closed", System.Type.GetType("System.Boolean"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        dcDataColumn = New DataColumn("TransactionID", System.Type.GetType("System.Int32"))
        dcDataColumn.ReadOnly = False
        dtDataTable.Columns.Add(dcDataColumn)

        mdsSettlements.Tables.Add(dtDataTable)
        dtDataTable = Nothing
        dcDataColumn = Nothing

        Return mdsSettlements
    End Function
End Class
