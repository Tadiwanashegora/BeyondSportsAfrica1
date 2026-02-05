using BeyondSportsNamibia.ViewModels;
using BeyondSportsNamibia.Models.ViewModels;


namespace BeyondSportsNamibia.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Basic Stats
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalBookings { get; set; }
        public int TotalTenants { get; set; }
        public int ActiveUsers { get; set; }
        public int ActiveProducts { get; set; }
        public int TodayBookings { get; set; }

        // Services
        public int TotalServices { get; set; }
        public int ActiveServices { get; set; }

        // Employees
        public int TotalEmployees { get; set; }
        public int AvailableEmployees { get; set; }

        // Financial
        public decimal TotalRevenue { get; set; }
        public decimal RevenueGrowth { get; set; }

        // Inventory
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }

        // Categories & Carts
        public int TotalCategories { get; set; }
        public int ActiveCartItems { get; set; }

        // Lists
        public List<Users> RecentUsers { get; set; } = new List<Users>();
        
        public int TotalOrders { get; set; }
        
    }

    public class AdminReportsViewModel
    {
        public Dictionary<string, int> BookingsByMonth { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, decimal> RevenueByMonth { get; set; } = new Dictionary<string, decimal>();
        public List<AdminProductPerformance> TopProducts { get; set; } = new List<AdminProductPerformance>();
        public List<AdminProductPerformance> TopServices { get; set; } = new List<AdminProductPerformance>();
        public List<EmployeePerformanceViewModel> EmployeePerformance { get; set; } = new List<EmployeePerformanceViewModel>();
    }

    // Specific ProductPerformance for Admin to avoid ambiguity
    public class AdminProductPerformance
    {
        public string ProductName { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int BookingsCount { get; set; }
        public int OrdersCount { get; set; }
    }

    public class EmployeePerformanceViewModel
    {
        public string EmployeeName { get; set; }
        public int TotalBookings { get; set; }
        public int ServicesAssigned { get; set; }
        public string Skills { get; set; }
        public bool IsAvailable { get; set; }
    }
}