var results = dbContext.Users.Where(u => u.Email.Contains("example")).ToList();

var expensiveProducts = dbContext.Products
    .Where(p => p.Category == "Электроника" && p.Price > 10000)
    .ToList();

var multiSortedOrders = dbContext.Orders
    .OrderBy(o => o.Date)
    .ThenBy(o => o.TotalAmount)
    .ToList();
