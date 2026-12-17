using DevExpress.DXperience.Demos;
using System;

namespace DevExpress.ApplicationUI.Demos {
    public partial class StockData {
        public decimal ClosePrice { get; set; }
        public DateTime Date { get; set; }
        public decimal HighPrice { get; set; }
        public decimal LowPrice { get; set; }
        public decimal OpenPrice { get; set; }
        public int Volumne { get; set; }
    }
    public static class StockDataCreator {
        const int BeginDate = 40000;
        public static StockData GetData(int index) {
            int delta = TutorialConstants.Random.Next(-5, 5);
            StockData data = new StockData();
            data.Date = DateTime.FromOADate(BeginDate + index);
            data.HighPrice = TutorialConstants.Random.Next(20 + delta, 30 + delta) + TutorialConstants.Random.Next(0, 100) / 100m;
            data.LowPrice = TutorialConstants.Random.Next(10 + delta, 18 + delta) + TutorialConstants.Random.Next(0, 100) / 100m;
            data.OpenPrice = TutorialConstants.Random.Next(20 + delta, 25 + delta) + TutorialConstants.Random.Next(0, 100) / 100m;
            data.ClosePrice = TutorialConstants.Random.Next(15 + delta, 20 + delta) + TutorialConstants.Random.Next(0, 100) / 100m;
            data.Volumne = TutorialConstants.Random.Next(10000, 18000);
            return data;
        }
    }
}
