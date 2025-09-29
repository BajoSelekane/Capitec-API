using Microsoft.AspNetCore.Mvc;
using Capitec_API.Commands;
using Capitec_API.Queries;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Capitec_API.Controllers
{
 

    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<InvoicesController> _logger;

        public InvoicesController(IMediator mediator, ILogger<InvoicesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices()
        {
            _logger.LogInformation("API call: GetInvoices");
            try
            {
                var invoices = await _mediator.Send(new GetInvoicesQuery());
                return Ok(invoices);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetInvoices API call.");
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceCommand command)
        {
            _logger.LogInformation("API call: CreateInvoice for customer: {CustomerName}", command.CustomerName);
            try
            {
                var newInvoiceId = await _mediator.Send(command);
                return Ok(new { Id = newInvoiceId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateInvoice API call for customer: {CustomerName}", command.CustomerName);
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
