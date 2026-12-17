using CatalogStore.UI.Models.Goals;
using CatalogStore.UI.Models.Order;
using CatalogStore.UI.Models.Sales;
using CatalogStore.UI.Models.Seller;
using CatalogStore.UI.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogStore.UI.Controllers
{
    // Vendedores (solo administración): la lista de perfiles y el perfil de cada uno, con sus metas, ventas y órdenes.
    // Todo sale de las APIs que ya existen (api/User, api/Goal, api/Sale, api/Order); aquí solo se arma la pantalla.
    // Cambiar datos, rol o estado del usuario se hace donde siempre (Usuarios); las metas, desde el propio perfil.
    [Authorize(Roles = "Admin,AdminIT")]
    public class SellerController : Controller
    {
        private const string SellerRole = "Vendedor";
        private readonly IHttpClientFactory _httpClientFactory;
        public SellerController(IHttpClientFactory httpClientFactory) { _httpClientFactory = httpClientFactory; }

        // GET: Seller — todos los vendedores con su avance del mes.
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("BackendApi");
            var users = await ReadAsync<List<UserViewModel>>(client, "api/User") ?? new();
            var team = await ReadAsync<TeamGoalsViewModel>(client, "api/Goal/team") ?? new TeamGoalsViewModel();

            var cards = users
                .Where(u => u.Roles.Contains(SellerRole))
                .Select(u => new SellerCardViewModel
                {
                    User = u,
                    Progress = team.Sellers.FirstOrDefault(p => string.Equals(p.Seller, u.Email, StringComparison.OrdinalIgnoreCase))
                })
                .OrderByDescending(c => c.User.IsActive)
                .ThenBy(c => c.DisplayName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            return View(new SellerIndexViewModel { Period = team.Period, Sellers = cards });
        }

        // GET: Seller/Details/{id}?year=2026&month=10 — el perfil de un vendedor.
        public async Task<IActionResult> Details(Guid id, int? year, int? month)
        {
            var client = _httpClientFactory.CreateClient("BackendApi");
            var user = await ReadAsync<UserViewModel>(client, $"api/User/{id}");
            if (user is null) return NotFound();

            var period = PeriodQuery(year, month);
            var team = await ReadAsync<TeamGoalsViewModel>(client, "api/Goal/team" + period) ?? new TeamGoalsViewModel();
            var email = Uri.EscapeDataString(user.Email);
            var history = await ReadAsync<List<GoalHistoryItem>>(client, $"api/Goal/history?seller={email}") ?? new();
            var sales = await ReadAsync<List<SaleListItemViewModel>>(client, $"api/Sale?seller={email}") ?? new();
            var orders = await ReadAsync<List<OrderListItemViewModel>>(client, $"api/Order?seller={email}") ?? new();

            var progress = team.Sellers.FirstOrDefault(p => string.Equals(p.Seller, user.Email, StringComparison.OrdinalIgnoreCase))
                           ?? new SellerProgress { Seller = user.Email, FullName = user.FullName };

            ViewData["SelfId"] = User.FindFirst("sub")?.Value;
            return View(new SellerProfileViewModel
            {
                User = user,
                Period = team.Period,
                Progress = progress,
                History = history,
                Sales = sales.OrderByDescending(s => s.SaleDate).ToList(),
                Orders = orders.OrderByDescending(o => o.CreatedOn).ToList()
            });
        }

        private static string PeriodQuery(int? year, int? month) =>
            year.HasValue && month.HasValue ? $"?year={year.Value}&month={month.Value}" : string.Empty;

        // null si la API no responde bien: la pantalla se arma igual, con lo que haya.
        private static async Task<T?> ReadAsync<T>(HttpClient client, string url) where T : class
        {
            try
            {
                var response = await client.GetAsync(url);
                return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<T>() : null;
            }
            catch (HttpRequestException) { return null; }
        }
    }
}
