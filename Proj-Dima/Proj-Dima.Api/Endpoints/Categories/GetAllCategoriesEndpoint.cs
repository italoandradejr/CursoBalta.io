using Microsoft.AspNetCore.Mvc;
using Proj_Dima.Api.Common.Api;
using Proj_Dima.Core;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Categories;
using Proj_Dima.Core.Responses;

namespace Proj_Dima.Api.Endpoints.Categories
{
    public class GetAllCategoriesEndpoint : IEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
       app.MapGet("/", HandleAsync)
       .WithName("Categories: Get all Id")
       .WithSummary("Recupera todas as categorias")
       .WithDescription("Recupera todas as categorias")
       .WithOrder(5)
       .Produces<PagedResponse<List<Category>?>>();

        private static async Task<IResult> HandleAsync(
            ICategoryHandler handler,
            [FromQuery] int pageNumber = Configuration.DefaultPageNumber,
            [FromQuery] int pageSize = Configuration.DefaultPageSize)
        {

            var request = new GetAllCategoriesRequest
            {
                UserId = "teste@teste.io",
                PageNumber = pageNumber,
                PageSize = pageSize,
            };

            var result = await handler.GetAllAsync(request);
            return result.IsSuccess
                ? TypedResults.Ok(result)
                : TypedResults.BadRequest(result);
        }
    }
}
