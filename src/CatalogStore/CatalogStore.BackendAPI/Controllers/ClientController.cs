using CatalogStore.BackendAPI.DTO.Client;
using CatalogStore.BackendAPI.Services.Client;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace CatalogStore.BackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize(Roles = "Admin,AdminIT,Vendedor,Bodega")]
    public class ClientController : ControllerBase
    {
        private readonly IClientServices _services;
        public ClientController(IClientServices clientServices) { _services = clientServices; }
        // GET: api/<ClientController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _services.GetAllClientsAsync();
            return Ok(clients);
        }
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var clients = await _services.GetActiveClientsAsync();
            return Ok(clients);
        }

        // GET api/<ClientController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var client = await _services.GetClientAsync(id);
            if (client == null) return NotFound();
            return Ok(client);
        }
        // GET api/<ClientController>/5
        [HttpGet("lookup")]
        public async Task<IActionResult> GetLookup(string identification)
        {
            var result = await _services.LookupAsync(identification);
            return Ok(result);
        }

        // GET api/Client/5/credit-status — mora del cliente (ventas vencidas, si está bloqueado, excepción vigente)
        [HttpGet("{id:int}/credit-status")]
        public async Task<IActionResult> GetCreditStatus(int id, [FromServices] ICreditBlockServices creditBlock)
        {
            var status = await creditBlock.GetStatusAsync(id);
            return status is null ? NotFound(new { message = CreditBlockServices.NotFoundMessage }) : Ok(status);
        }

        // PUT api/Client/5/credit-override — el administrador deja vender a un cliente bloqueado hasta una fecha, con motivo
        [HttpPut("{id:int}/credit-override")]
        [Authorize(Roles = "Admin,AdminIT")]
        public async Task<IActionResult> PutCreditOverride(int id, [FromBody] SetCreditOverrideDTO dto, [FromServices] ICreditBlockServices creditBlock)
        {
            var user = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value ?? "Sistema";
            return ToCreditResponse(await creditBlock.SetOverrideAsync(id, dto, user));
        }

        // DELETE api/Client/5/credit-override — retira la excepción
        [HttpDelete("{id:int}/credit-override")]
        [Authorize(Roles = "Admin,AdminIT")]
        public async Task<IActionResult> DeleteCreditOverride(int id, [FromServices] ICreditBlockServices creditBlock)
        {
            var user = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value ?? "Sistema";
            return ToCreditResponse(await creditBlock.ClearOverrideAsync(id, user));
        }

        private IActionResult ToCreditResponse(CatalogStore.BackendAPI.DTO.Common.OperationResult result)
        {
            if (result.Success) return Ok(new { id = result.Id });
            return result.Error == CreditBlockServices.NotFoundMessage
                ? NotFound(new { message = result.Error })
                : BadRequest(new { message = result.Error });
        }

        // POST api/<ClientController>
        [HttpPost]
        [Authorize(Roles = "Admin,AdminIT,Vendedor")]
        public async Task<IActionResult> Post([FromBody] AddClientDTO cliente)
        {
            bool isAdmin = User.IsInRole("Admin") || User.IsInRole("AdminIT");
            cliente.CreatedBy = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value ?? "Sistema";
            var id = await _services.AddAsync(cliente, isAdmin);
            if (id == 0)
                return BadRequest(new { message = "Ya existe un cliente con esa identificación, favor contactar al administrador." });
            return CreatedAtAction(nameof(Get), new { id }, cliente);
        }

        // PUT api/<ClientController>/5
        [HttpPut("{id}/update")]
        [Authorize(Roles = "Admin,AdminIT,Vendedor")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateClientDTO cliente)
        {
            cliente.ModifiedBy = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value ?? "Sistema";
            var updated = await _services.UpdateAsync(id,cliente);
            if(!updated) return NotFound();
            return Ok(cliente);
        }
        [HttpPut("{id}/inactivate")]
        [Authorize(Roles = "Admin,AdminIT")]
        public async Task<IActionResult> PutInactivate(int id, [FromBody] UpdateClientDTO cliente)
        {
            cliente.ModifiedBy = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value ?? "Sistema";
            var updated = await _services.InactivateAsync(id,cliente);
            if(!updated) return NotFound();
            return Ok(cliente);
        }

        // DELETE api/<ClientController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,AdminIT")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _services.DeleteAsync(id);
            if(!deleted) return NotFound();
            return Ok();
        }
    }
}
