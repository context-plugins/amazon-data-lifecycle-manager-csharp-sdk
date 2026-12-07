using System.Threading;
using System.Threading.Tasks;
using AmazonDataLifecycleManager.Core.Models;

namespace AmazonDataLifecycleManager.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
