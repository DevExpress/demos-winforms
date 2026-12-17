#If NET
using System.Collections.Generic;
using DevExpress.AI.Demos.Models;

namespace DevExpress.AI.Demos.Services.AGUIServerTools {
    public interface IAGUIServerToolsOrderDataProvider {
        IEnumerable<OrderDetails> GetData();
    }
}
#End If
