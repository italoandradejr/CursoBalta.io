using Microsoft.AspNetCore.Mvc;
using Proj_Dima.Api.Common.Api;
using Proj_Dima.Core;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Categories;
using Proj_Dima.Core.Requests.Transactions;
using Proj_Dima.Core.Responses;

namespace Proj_Dima.Api.Endpoints.Transactions
{
    public class GetTrasactionsByPeriodEndpoint : IEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
      app.MapGet("/", HandleAsync)
      .WithName("Transactions: Get all Id")
      .WithSummary("Recupera todas as transações")
      .WithDescription("Recupera todas as transações")
      .WithOrder(5)
      .Produces<PagedResponse<List<Transaction>?>>();

        private static async Task<IResult> HandleAsync(
            ITransactionHandler handler,
            DateTime? startDate,
            DateTime? endDate,
            [FromQuery] int pageNumber = Configuration.DefaultPageNumber,
            [FromQuery] int pageSize = Configuration.DefaultPageSize)
        {

            var request = new GetTransactionByPeriodRequest
            {
                UserId = "teste@teste.io",
                PageNumber = pageNumber,
                PageSize = pageSize,
                StartDate = startDate,
                EndDate = endDate,
            };

            var result = await handler.GetByPeriodAsync(request);
            return result.IsSuccess
                ? TypedResults.Ok(result)
                : TypedResults.BadRequest(result);
        }
    }
}
