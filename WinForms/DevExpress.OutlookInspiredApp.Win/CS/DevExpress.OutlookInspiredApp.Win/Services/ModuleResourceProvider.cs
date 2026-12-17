using DevExpress.DevAV.Common.Utils;
using DevExpress.IconLibrary;

namespace DevExpress.DevAV.Services {
    public interface IModuleResourceProvider {
        string GetCaption(ModuleType moduleType);
        string GetModuleImageUri(ModuleType moduleType, bool smallImage = false);
    }
    
    public class ModuleResourceProvider : IModuleResourceProvider {
        public string GetCaption(ModuleType moduleType) {
            switch(moduleType) {
                case ModuleType.Unknown:
                    return null;
                case ModuleType.EmployeesPeek:
                case ModuleType.EmployeesFilterPane:
                    return "Employees";
                case ModuleType.CustomersPeek:
                case ModuleType.CustomersFilterPane:
                    return "Customers";
                case ModuleType.ProductsPeek:
                case ModuleType.ProductsFilterPane:
                    return "Products";
                case ModuleType.Orders:
                case ModuleType.OrdersFilterPane:
                    return "Sales";
                case ModuleType.Quotes:
                case ModuleType.QuotesFilterPane:
                    return "Opportunities";
                case ModuleType.Tasks:
                case ModuleType.TasksFilterPane:
                    return "Tasks";
                default:
                    return moduleType.ToString();
            }
        }
        public virtual string GetModuleImageUri(ModuleType moduleType, bool smallImage = false) {
            Icon icon;
            switch(moduleType) {
                case ModuleType.Employees:
                case ModuleType.EmployeesFilterPane:
                    icon = Icons.User;
                    break;
                case ModuleType.Customers:
                case ModuleType.CustomersFilterPane:
                    icon = Icons.UserCase;
                    break;
                case ModuleType.Products:
                case ModuleType.ProductsFilterPane:
                    icon = Icons.BoxIsometric;
                    break;
                case ModuleType.Orders:
                case ModuleType.OrdersFilterPane:
                    icon = Icons.CartCoins;
                    break;
                case ModuleType.Quotes:
                case ModuleType.QuotesFilterPane:
                    icon = Icons.ArrowTrendingUpGreen;
                    break;
                case ModuleType.Tasks:
                case ModuleType.TasksFilterPane:
                    return smallImage ?
                        "resource://DevExpress.DevAV.Resources.Modules.Tasks.svg?Size=16x16" :
                        "resource://DevExpress.DevAV.Resources.Modules.Tasks.svg";
                case ModuleType.Unknown:
                    return null;
                default:
                    return null;
            }
            if(smallImage)
                icon.Size = IconSize.Size16;
            return icon;
        }
    }
}
