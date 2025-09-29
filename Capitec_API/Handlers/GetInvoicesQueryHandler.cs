using Capitec_API.Models;
using Capitec_API.Queries;
using Dapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;


namespace Capitec_API.Handlers
{
  

    public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, List<Invoice>>
    {
        private readonly string _connectionString;
        private readonly ILogger<GetInvoicesQueryHandler> _logger;

        public GetInvoicesQueryHandler(IConfiguration configuration, ILogger<GetInvoicesQueryHandler> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        public async Task<List<Invoice>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Retrieving all invoices.");

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    var jsonResult = await connection.QuerySingleAsync<string>(
                        "sp_GetInvoices",
                        commandType: System.Data.CommandType.StoredProcedure);

                    var invoices = JsonSerializer.Deserialize<List<Invoice>>(jsonResult);
                    _logger.LogInformation("Retrieved {Count} invoices.", invoices.Count);
                    return invoices;
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error while retrieving invoices.");
                throw new Exception($"Database error: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving invoices.");
                throw new Exception($"Error retrieving invoices: {ex.Message}", ex);
            }
        }
    }
}
