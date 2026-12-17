#If NET
using System;
using System.Collections.Generic;
using DevExpress.AI.Demos.Models;
using DevExpress.AI.Demos.Services.AGUIServerTools;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.AGUIServerTools {
    public class AGUIServerToolsFunctions {
        public const string GetOrdersToolName = "get_orders";
        public const string GetOrderDetailsToolName = "get_order_details";
        public const string DeleteOrderToolName = "delete_order";

        readonly IList<AITool> tools;

        public AGUIServerToolsFunctions(IAGUIServerToolsOrderRepository repository) {
            tools = new List<AITool> {
                AIFunctionFactory.Create(
                    (Func<string, IReadOnlyList<OrderSummary>>)repository.GetOrders,
                    new AIFunctionFactoryOptions {
                        Name = GetOrdersToolName,
                        Description = "Returns a compact list of open sales orders, optionally filtered by status."
                    }),
                AIFunctionFactory.Create(
                    (Func<string, OrderDetails>)repository.GetOrderDetails,
                    new AIFunctionFactoryOptions {
                        Name = GetOrderDetailsToolName,
                        Description = "Returns detailed information for a specific sales order."
                    }),
                AIFunctionFactory.Create(
                    (Func<string, DeletedOrderResult>)repository.DeleteOrder,
                    new AIFunctionFactoryOptions {
                        Name = DeleteOrderToolName,
                        Description = "Deletes a sales order."
                    })
            };
        }

        public IList<AITool> GetOrdersTools() => tools;
    }
}
#End If
