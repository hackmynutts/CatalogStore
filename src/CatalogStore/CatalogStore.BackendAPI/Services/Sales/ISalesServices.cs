using CatalogStore.BackendAPI.DTO.Common;
using CatalogStore.BackendAPI.DTO.Sales;
using CatalogStore.BackendAPI.Models.Order;
using CatalogStore.BackendAPI.Models.SalesHeader;

namespace CatalogStore.BackendAPI.Services.Sales
{
    // Ventas: nacen al completar una orden (CreateFromOrderAsync, sin guardar) y después se cobran con abonos.
    // El vendedor ve y cobra solo sus ventas (Seller); el admin todas. Anular un abono es solo de admin.
    public interface ISalesServices
    {
        Task<SalesHeader> CreateFromOrderAsync(Order order, string createdBy, DateTime now);

        Task<SaleDTO?> GetAsync(int salesHeaderId, string user, bool isAdmin);
        Task<SaleDTO?> GetByOrderAsync(int orderId, string user, bool isAdmin);
        // seller: solo lo respetan quienes ven todas las ventas (administración, Bodega); el vendedor siempre recibe las suyas.
        Task<List<SaleListItemDTO>> GetListAsync(PaymentStatus? status, int? clientId, bool overdueOnly, string user, bool isAdmin, string? seller = null);

        Task<OperationResult> RegisterPaymentAsync(int salesHeaderId, AddSalePaymentDTO dto, string user, bool isAdmin);
        Task<OperationResult> VoidPaymentAsync(int salesHeaderId, int salesPaymentId, VoidSalePaymentDTO dto, string user, bool isAdmin);
        // Solo admin: unidades defectuosas de una línea se cambian por las mismas del mismo producto. Registra el cambio en la
        // venta y saca la unidad de reemplazo del stock (Merma). No cambia totales, abonos ni factura.
        Task<OperationResult> ExchangeAsync(int salesHeaderId, ExchangeSaleDTO dto, string user, bool isAdmin);
        // Solo admin y sin abonos vigentes: devuelve el stock, la venta queda Anulada y su orden Retornada.
        Task<OperationResult> VoidSaleAsync(int salesHeaderId, VoidSaleDTO dto, string user, bool isAdmin);
        // Reenvía por correo el tiquete (no fiscal) de una venta sin IVA al correo que el cliente tiene registrado.
        Task<OperationResult> SendReceiptByEmailAsync(int salesHeaderId, string user, bool isAdmin);
    }
}
