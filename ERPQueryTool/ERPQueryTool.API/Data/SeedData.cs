namespace ERPQueryTool.API.Data;

public static class SeedData
{
    public static void Initialize(ERPContext context)
    {
        if (context.Customers.Any()) return;

        var customers = new List<Customer>
        {
            new() { Name = "Acme Corp", Region = "North", Email = "orders@acme.com", Phone = "555-0101", CreatedAt = DateTime.Now.AddYears(-3) },
            new() { Name = "GlobalTech Ltd", Region = "South", Email = "procurement@globaltech.com", Phone = "555-0102", CreatedAt = DateTime.Now.AddYears(-2) },
            new() { Name = "NextGen Industries", Region = "East", Email = "supply@nextgen.com", Phone = "555-0103", CreatedAt = DateTime.Now.AddYears(-1) },
            new() { Name = "Pinnacle Solutions", Region = "West", Email = "ops@pinnacle.com", Phone = "555-0104", CreatedAt = DateTime.Now.AddMonths(-8) },
            new() { Name = "BlueStar Manufacturing", Region = "North", Email = "buying@bluestar.com", Phone = "555-0105", CreatedAt = DateTime.Now.AddMonths(-6) },
            new() { Name = "Apex Distributors", Region = "South", Email = "orders@apexdist.com", Phone = "555-0106", CreatedAt = DateTime.Now.AddMonths(-4) },
            new() { Name = "Titan Logistics", Region = "East", Email = "supplies@titan.com", Phone = "555-0107", CreatedAt = DateTime.Now.AddMonths(-3) },
            new() { Name = "Quantum Retail", Region = "West", Email = "wholesale@quantum.com", Phone = "555-0108", CreatedAt = DateTime.Now.AddMonths(-2) },
        };
        context.Customers.AddRange(customers);

        var products = new List<Product>
        {
            new() { Name = "Industrial Servo Motor", Category = "Machinery", UnitPrice = 1250.00m, StockQuantity = 45, Supplier = "MotorWorld Inc" },
            new() { Name = "Control Panel Unit", Category = "Electronics", UnitPrice = 3400.00m, StockQuantity = 12, Supplier = "ElectroBase" },
            new() { Name = "Hydraulic Cylinder", Category = "Machinery", UnitPrice = 890.00m, StockQuantity = 78, Supplier = "HydroTech" },
            new() { Name = "Steel Fastener Kit", Category = "Hardware", UnitPrice = 45.00m, StockQuantity = 500, Supplier = "FastenPro" },
            new() { Name = "PLC Controller", Category = "Electronics", UnitPrice = 5600.00m, StockQuantity = 8, Supplier = "ElectroBase" },
            new() { Name = "Conveyor Belt 10m", Category = "Machinery", UnitPrice = 2100.00m, StockQuantity = 30, Supplier = "BeltDirect" },
            new() { Name = "Safety Helmet", Category = "Safety", UnitPrice = 35.00m, StockQuantity = 200, Supplier = "SafeGuard Co" },
            new() { Name = "Pneumatic Compressor", Category = "Machinery", UnitPrice = 4200.00m, StockQuantity = 15, Supplier = "AirTech" },
            new() { Name = "Bearing Assembly", Category = "Hardware", UnitPrice = 180.00m, StockQuantity = 150, Supplier = "BearingHub" },
            new() { Name = "Digital Caliper", Category = "Instruments", UnitPrice = 120.00m, StockQuantity = 60, Supplier = "MeasurePro" },
        };
        context.Products.AddRange(products);
        context.SaveChanges();

        var rand = new Random(42);
        var statuses = new[] { "Pending", "Processing", "Shipped", "Delivered", "Delayed" };
        var priorities = new[] { "Low", "Medium", "High", "Critical" };
        var orders = new List<Order>();

        for (int i = 0; i < 60; i++)
        {
            var orderDate = DateTime.Now.AddDays(-rand.Next(1, 90));
            var status = statuses[rand.Next(statuses.Length)];
            var order = new Order
            {
                CustomerId = customers[rand.Next(customers.Count)].CustomerId,
                OrderDate = orderDate,
                ShippedDate = status is "Shipped" or "Delivered" ? orderDate.AddDays(rand.Next(1, 5)) : null,
                Status = status,
                Priority = priorities[rand.Next(priorities.Length)],
                TotalAmount = 0,
                ShippingAddress = $"{rand.Next(100, 999)} Industrial Ave, Zone {rand.Next(1, 10)}"
            };
            orders.Add(order);
        }
        context.Orders.AddRange(orders);
        context.SaveChanges();

        var orderItems = new List<OrderItem>();
        foreach (var order in orders)
        {
            int itemCount = rand.Next(1, 4);
            decimal total = 0;
            var usedProducts = new HashSet<int>();
            for (int j = 0; j < itemCount; j++)
            {
                var product = products[rand.Next(products.Count)];
                if (usedProducts.Contains(product.ProductId)) continue;
                usedProducts.Add(product.ProductId);
                int qty = rand.Next(1, 10);
                var item = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = product.ProductId,
                    Quantity = qty,
                    UnitPrice = product.UnitPrice
                };
                total += qty * product.UnitPrice;
                orderItems.Add(item);
            }
            order.TotalAmount = total;
        }
        context.OrderItems.AddRange(orderItems);

        var suppliers = new List<Supplier>
        {
            new() { Name = "MotorWorld Inc", ContactEmail = "sales@motorworld.com", Country = "USA", TotalContractValue = 250000, IsActive = true },
            new() { Name = "ElectroBase", ContactEmail = "b2b@electrobase.de", Country = "Germany", TotalContractValue = 480000, IsActive = true },
            new() { Name = "HydroTech", ContactEmail = "orders@hydrotech.jp", Country = "Japan", TotalContractValue = 120000, IsActive = true },
            new() { Name = "FastenPro", ContactEmail = "trade@fastenpro.com", Country = "India", TotalContractValue = 35000, IsActive = true },
            new() { Name = "BeltDirect", ContactEmail = "sales@beltdirect.com", Country = "USA", TotalContractValue = 95000, IsActive = false },
            new() { Name = "SafeGuard Co", ContactEmail = "orders@safeguard.ca", Country = "Canada", TotalContractValue = 22000, IsActive = true },
            new() { Name = "AirTech", ContactEmail = "wholesale@airtech.com", Country = "USA", TotalContractValue = 310000, IsActive = true },
        };
        context.Suppliers.AddRange(suppliers);

        var employees = new List<Employee>
        {
            new() { FullName = "Sarah Mitchell", Department = "Operations", Role = "Manager", Salary = 85000, HireDate = DateTime.Now.AddYears(-5) },
            new() { FullName = "James Okafor", Department = "Procurement", Role = "Senior Buyer", Salary = 72000, HireDate = DateTime.Now.AddYears(-3) },
            new() { FullName = "Priya Sharma", Department = "Logistics", Role = "Coordinator", Salary = 58000, HireDate = DateTime.Now.AddYears(-2) },
            new() { FullName = "Carlos Rivera", Department = "Sales", Role = "Account Manager", Salary = 67000, HireDate = DateTime.Now.AddYears(-4) },
            new() { FullName = "Emma Wilson", Department = "Finance", Role = "Analyst", Salary = 63000, HireDate = DateTime.Now.AddMonths(-18) },
            new() { FullName = "David Chen", Department = "IT", Role = "Systems Engineer", Salary = 91000, HireDate = DateTime.Now.AddYears(-6) },
            new() { FullName = "Ayesha Khan", Department = "Operations", Role = "Supervisor", Salary = 74000, HireDate = DateTime.Now.AddYears(-1) },
        };
        context.Employees.AddRange(employees);

        context.SaveChanges();
    }
}