Imports DevExpress.IconLibrary

Namespace DevExpress.DevAV.Services

    Public Interface IModuleResourceProvider

        Function GetCaption(ByVal moduleType As ModuleType) As String

        Function GetModuleImageUri(ByVal moduleType As ModuleType, ByVal Optional smallImage As Boolean = False) As String

    End Interface

    Public Class ModuleResourceProvider
        Implements IModuleResourceProvider

        Public Function GetCaption(ByVal moduleType As ModuleType) As String Implements IModuleResourceProvider.GetCaption
            Select Case moduleType
                Case ModuleType.Unknown
                    Return Nothing
                Case ModuleType.EmployeesPeek, ModuleType.EmployeesFilterPane
                    Return "Employees"
                Case ModuleType.CustomersPeek, ModuleType.CustomersFilterPane
                    Return "Customers"
                Case ModuleType.ProductsPeek, ModuleType.ProductsFilterPane
                    Return "Products"
                Case ModuleType.Orders, ModuleType.OrdersFilterPane
                    Return "Sales"
                Case ModuleType.Quotes, ModuleType.QuotesFilterPane
                    Return "Opportunities"
                Case ModuleType.Tasks, ModuleType.TasksFilterPane
                    Return "Tasks"
                Case Else
                    Return moduleType.ToString()
            End Select
        End Function

        Public Overridable Function GetModuleImageUri(ByVal moduleType As ModuleType, ByVal Optional smallImage As Boolean = False) As String Implements IModuleResourceProvider.GetModuleImageUri
            Dim icon As Icon
            Select Case moduleType
                Case ModuleType.Employees, ModuleType.EmployeesFilterPane
                    icon = Icons.User
                Case ModuleType.Customers, ModuleType.CustomersFilterPane
                    icon = Icons.UserCase
                Case ModuleType.Products, ModuleType.ProductsFilterPane
                    icon = Icons.BoxIsometric
                Case ModuleType.Orders, ModuleType.OrdersFilterPane
                    icon = Icons.CartCoins
                Case ModuleType.Quotes, ModuleType.QuotesFilterPane
                    icon = Icons.ArrowTrendingUpGreen
                Case ModuleType.Tasks, ModuleType.TasksFilterPane
                    Return If(smallImage, "resource://DevExpress.DevAV.Resources.Modules.Tasks.svg?Size=16x16", "resource://DevExpress.DevAV.Resources.Modules.Tasks.svg")
                Case ModuleType.Unknown
                    Return Nothing
                Case Else
                    Return Nothing
            End Select

            If smallImage Then icon.Size = IconSize.Size16
            Return icon
        End Function
    End Class
End Namespace
