using System.Threading;
using System.Threading.Tasks;
using Aembit.Core.Models;

namespace Aembit.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
