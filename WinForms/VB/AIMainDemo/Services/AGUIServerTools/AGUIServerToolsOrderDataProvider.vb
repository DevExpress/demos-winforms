#If NET
using System;
using System.Collections.Generic;
using DevExpress.AI.Demos.Models;

namespace DevExpress.AI.Demos.Services.AGUIServerTools {
    public class AGUIServerToolsOrderDataProvider : IAGUIServerToolsOrderDataProvider {
        public IEnumerable<OrderDetails> GetData() => data;

        readonly List<OrderDetails> data = new List<OrderDetails> {
            new OrderDetails(
            "PO-239383",
            "Electronics Depot",
            "Processing",
            "Priority",
            new DateOnly(2026, 06, 23),
            new DateOnly(2026, 06, 29),
            "San Diego, CA",
            5750.00m,
            "Warehouse is picking and packing the line items.",
            new List<OrderLine> {
                new OrderLine("P-0015", "Projector PlusHD", 5, 600.00m),
                new OrderLine("P-0002", "SuperHD Video Player", 10, 275.00m)
            }),
            new OrderDetails(
            "PO-239755",
            "K&S Music",
            "Ready to ship",
            "Standard",
            new DateOnly(2026, 06, 24),
            new DateOnly(2026, 06, 28),
            "Salt Lake City, UT",
            10765.00m,
            "Carrier label created. Awaiting scheduled pickup.",
            new List<OrderLine> {
                new OrderLine("P-0019", "ExcelRemote IP", 5, 155.00m),
                new OrderLine("P-0005", "SuperLCD 42", 10, 999.00m)
            }),
            new OrderDetails(
            "PO-238630",
            "Super Mart of the West",
            "Shipped",
            "Expedited",
            new DateOnly(2026, 06, 25),
            new DateOnly(2026, 06, 27),
            "Los Angeles, CA",
            17800.00m,
            "Tracking 501965/NET5461 is in transit with UPS.",
            new List<OrderLine> {
                new OrderLine("P-0016", "Projector PlusHT", 10, 900.00m),
                new OrderLine("P-0004", "SuperLED 50", 8, 1100.00m)
            }),
            new OrderDetails(
            "PO-240997",
            "Tom's Club",
            "On hold",
            "Review",
            new DateOnly(2026, 06, 26),
            null,
            "Phoenix, AZ",
            4350.00m,
            "Awaiting manager approval before the order is released.",
            new List<OrderLine> {
                new OrderLine("P-0015", "Projector PlusHD", 5, 600.00m),
                new OrderLine("P-0018", "ExcelRemote Bluetooth", 10, 135.00m)
            }),
            new OrderDetails(
            "PO-241531",
            "E-Mart",
            "Processing",
            "Standard",
            new DateOnly(2026, 06, 26),
            new DateOnly(2026, 07, 01),
            "Anaheim, CA",
            4950.00m,
            "Warehouse is picking and packing the line items.",
            new List<OrderLine> {
                new OrderLine("P-0001", "HD Video Player", 10, 220.00m),
                new OrderLine("P-0002", "SuperHD Video Player", 10, 275.00m)
            }),
            new OrderDetails(
            "PO-243586",
            "Circuit Town",
            "Ready to ship",
            "Priority",
            new DateOnly(2026, 06, 27),
            new DateOnly(2026, 06, 30),
            "San Diego, CA",
            16700.00m,
            "Carrier label created. Awaiting scheduled pickup.",
            new List<OrderLine> {
                new OrderLine("P-0016", "Projector PlusHT", 10, 900.00m),
                new OrderLine("P-0004", "SuperLED 50", 7, 1100.00m)
            }),
            new OrderDetails(
            "PO-245476",
            "Video Emporium",
            "Processing",
            "Expedited",
            new DateOnly(2026, 06, 27),
            new DateOnly(2026, 07, 02),
            "San Jose, CA",
            5750.00m,
            "Warehouse is picking and packing the line items.",
            new List<OrderLine> {
                new OrderLine("P-0015", "Projector PlusHD", 5, 600.00m),
                new OrderLine("P-0002", "SuperHD Video Player", 10, 275.00m)
            }),
            new OrderDetails(
            "PO-241852",
            "Walters",
            "Shipped",
            "Standard",
            new DateOnly(2026, 06, 22),
            new DateOnly(2026, 06, 28),
            "Seattle, WA",
            2925.00m,
            "Tracking 589943/NET8048 is in transit with UPS.",
            new List<OrderLine> {
                new OrderLine("P-0002", "SuperHD Video Player", 5, 275.00m),
                new OrderLine("P-0019", "ExcelRemote IP", 10, 155.00m)
            }),
            new OrderDetails(
            "PO-242842",
            "StereoShack",
            "On hold",
            "Review",
            new DateOnly(2026, 06, 25),
            null,
            "Denver, CO",
            4350.00m,
            "Awaiting manager approval before the order is released.",
            new List<OrderLine> {
                new OrderLine("P-0015", "Projector PlusHD", 5, 600.00m),
                new OrderLine("P-0018", "ExcelRemote Bluetooth", 10, 135.00m)
            }),
            new OrderDetails(
            "PO-246946",
            "Braeburn",
            "Ready to ship",
            "Expedited",
            new DateOnly(2026, 06, 27),
            new DateOnly(2026, 06, 29),
            "Seattle, WA",
            5775.00m,
            "Carrier label created. Awaiting scheduled pickup.",
            new List<OrderLine> {
                new OrderLine("P-0001", "HD Video Player", 10, 220.00m),
                new OrderLine("P-0002", "SuperHD Video Player", 13, 275.00m)
            }),
            new OrderDetails(
            "PO-244282",
            "Premier Buy",
            "Processing",
            "Standard",
            new DateOnly(2026, 06, 24),
            new DateOnly(2026, 07, 03),
            "Albuquerque, NM",
            10765.00m,
            "Warehouse is picking and packing the line items.",
            new List<OrderLine> {
                new OrderLine("P-0019", "ExcelRemote IP", 5, 155.00m),
                new OrderLine("P-0005", "SuperLCD 42", 10, 999.00m)
            }),
            new OrderDetails(
            "PO-244750",
            "ElectrixMax",
            "Shipped",
            "Priority",
            new DateOnly(2026, 06, 23),
            new DateOnly(2026, 06, 27),
            "Eugene, OR",
            16200.00m,
            "Tracking 963705/FXRS9414 is in transit with FedEx.",
            new List<OrderLine> {
                new OrderLine("P-0005", "SuperLCD 42", 10, 990.00m),
                new OrderLine("P-0016", "Projector PlusHT", 7, 900.00m)
            }),
            new OrderDetails(
            "PO-246100",
            "Screen Shop",
            "Processing",
            "Standard",
            new DateOnly(2026, 06, 28),
            new DateOnly(2026, 07, 05),
            "Colorado Springs, CO",
            2925.00m,
            "Warehouse is picking and packing the line items.",
            new List<OrderLine> {
                new OrderLine("P-0002", "SuperHD Video Player", 5, 275.00m),
                new OrderLine("P-0019", "ExcelRemote IP", 10, 155.00m)
            })
        };
    }
}
#End If
