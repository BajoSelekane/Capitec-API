using Capitec_API.DTOs;
using MediatR;

namespace Capitec_API.Commands
{
    

    public class CreateInvoiceCommand : IRequest<int>
    {
        public required string CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public List<InvoiceItemDto> Items { get; set; }
    }

   
}
