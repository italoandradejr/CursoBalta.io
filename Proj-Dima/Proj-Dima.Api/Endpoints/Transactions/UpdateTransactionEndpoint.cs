using Proj_Dima.Api.Common.Api;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Transactions;
using Proj_Dima.Core.Responses;

namespace Proj_Dima.Api.Endpoints.Transactions
{
    public class UpdateTransactionEndpoint : IEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
          app.MapPut("/{id}", HandleAsync)
          .WithName("Transactions: Update")
          .WithSummary("Atualiza uma Transação")
          .WithDescription("Atualiza uma Transação")
          .WithOrder(2)
          .Produces<Response<Transaction?>>();

        private static async Task<IResult> HandleAsync(
            ITransactionHandler handler,
            UpdateTransactionRequest request,
            long id)
        {

            request.UserId = "teste@teste.io";
            request.Id = id;

            var result = await handler.UpdateAsync(request);
            return result.IsSuccess
                ? TypedResults.Ok(result)
                : TypedResults.BadRequest(result);
        }
    }
}
