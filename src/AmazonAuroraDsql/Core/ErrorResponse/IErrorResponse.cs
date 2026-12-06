using System.Threading;
using System.Threading.Tasks;
using AmazonAuroraDsql.Core.Models;

namespace AmazonAuroraDsql.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
