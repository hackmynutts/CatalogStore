using CatalogStore.UI.Models.Goals;
using CatalogStore.UI.Models.Order;
using CatalogStore.UI.Models.Sales;
using CatalogStore.UI.Models.User;

namespace CatalogStore.UI.Models.Seller
{
    // Una tarjeta de la lista de vendedores: la cuenta de usuario y su avance del mes (null si todavía no hay datos).
    public class SellerCardViewModel
    {
        public UserViewModel User { get; set; } = new();
        public SellerProgress? Progress { get; set; }
        public string DisplayName => string.IsNullOrWhiteSpace(User.FullName) ? User.Email : User.FullName;
        public string Initials => SellerUi.Initials(DisplayName);
    }

    public class SellerIndexViewModel
    {
        public GoalPeriod Period { get; set; } = new();
        public List<SellerCardViewModel> Sellers { get; set; } = new();
    }

    // El perfil de un vendedor: cuenta, metas del mes, historial, y sus ventas y órdenes.
    public class SellerProfileViewModel
    {
        public UserViewModel User { get; set; } = new();
        public GoalPeriod Period { get; set; } = new();
        public SellerProgress Progress { get; set; } = new();
        public List<GoalHistoryItem> History { get; set; } = new();
        public List<SaleListItemViewModel> Sales { get; set; } = new();
        public List<OrderListItemViewModel> Orders { get; set; } = new();

        public string DisplayName => string.IsNullOrWhiteSpace(User.FullName) ? User.Email : User.FullName;
        public string Initials => SellerUi.Initials(DisplayName);

        // Lo que sus clientes todavía le deben a la empresa por las ventas de este vendedor (sin las anuladas).
        public IEnumerable<SaleListItemViewModel> LiveSales => Sales.Where(s => s.PaymentStatus != PaymentStatus.Voided);
        public decimal Receivable => LiveSales.Sum(s => s.Balance);
        public int OverdueCount => LiveSales.Count(s => s.IsOverdue);
        public IEnumerable<OrderListItemViewModel> OpenOrders => Orders.Where(o => o.OrderStatus is OrderStatus.InProcess or OrderStatus.Pending);
    }

    public static class SellerUi
    {
        // Iniciales para el avatar: primera letra de las dos primeras palabras del nombre (o del correo).
        public static string Initials(string name)
        {
            var words = name.Split(new[] { ' ', '@', '.', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);
            var letters = words.Take(2).Select(w => char.ToUpperInvariant(w[0])).ToArray();
            return letters.Length == 0 ? "?" : new string(letters);
        }
    }
}
