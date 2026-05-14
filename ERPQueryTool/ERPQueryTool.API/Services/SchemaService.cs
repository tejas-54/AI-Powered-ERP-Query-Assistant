namespace ERPQueryTool.API.Services;

public class SchemaService
{
    public string GetSchemaDescription()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var weekStart = GetStartOfWeek().ToString("yyyy-MM-dd");
        var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToString("yyyy-MM-dd");

        return
            "You have access to a SQLite ERP database with these tables:\n\n" +
            "Customers(CustomerId, Name, Region, Email, Phone, CreatedAt)\n" +
            "Products(ProductId, Name, Category, UnitPrice, StockQuantity, Supplier)\n" +
            "Orders(OrderId, CustomerId, OrderDate, ShippedDate, Status, Priority, TotalAmount, ShippingAddress)\n" +
            "  - Status values: 'Pending', 'Processing', 'Shipped', 'Delivered', 'Delayed'\n" +
            "  - Priority values: 'Low', 'Medium', 'High', 'Critical'\n" +
            "OrderItems(OrderItemId, OrderId, ProductId, Quantity, UnitPrice)\n" +
            "Suppliers(SupplierId, Name, ContactEmail, Country, TotalContractValue, IsActive)\n" +
            "Employees(EmployeeId, FullName, Department, Role, Salary, HireDate)\n\n" +
            "Relationships:\n" +
            "- Orders.CustomerId -> Customers.CustomerId\n" +
            "- OrderItems.OrderId -> Orders.OrderId\n" +
            "- OrderItems.ProductId -> Products.ProductId\n\n" +
            "Date context: Today is " + today + "\n" +
            "'This week' means from " + weekStart + " to today.\n" +
            "'This month' means from " + monthStart + " to today.";
    }

    private static DateTime GetStartOfWeek()
    {
        var today = DateTime.Now.Date;
        int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
        return today.AddDays(-diff);
    }
}