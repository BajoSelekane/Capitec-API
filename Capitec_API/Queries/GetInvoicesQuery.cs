using Capitec_API.Models;
using MediatR;
using System.Collections.Generic;

namespace Capitec_API.Queries
{
 
    public class GetInvoicesQuery : IRequest<List<Invoice>> { }
}
