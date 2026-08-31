using Proj_Dima.Api.Common.Api;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Transactions;
using Proj_Dima.Core.Responses;

namespace Proj_Dima.Api.Endpoints.Transactions
{
    public class DeleteTransactionEndpoint: IEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
         app.MapDelete("/{id}", HandleAsync)
         .WithName("Transactions: Delete")
         .WithSummary("Exclui uma Transação")
         .WithDescription("Exclui uma Transação")
         .WithOrder(3)
         .Produces<Response<Transaction?>>();

        private static async Task<IResult> HandleAsync(
            ITransactionHandler handler,
            long id)
        {

            var request = new DeleteTransactionRequest
            {
                UserId = "teste@teste.io",
                Id = id
            };

            var result = await handler.DeleteAsync(request);
            return result.IsSuccess
                ? TypedResults.Ok(result)
                : TypedResults.BadRequest(result);
        }
    }
}
