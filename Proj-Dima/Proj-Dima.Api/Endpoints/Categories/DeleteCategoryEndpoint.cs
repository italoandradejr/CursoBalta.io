 using Proj_Dima.Api.Common.Api;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Categories;
using Proj_Dima.Core.Responses;

namespace Proj_Dima.Api.Endpoints.Categories
{
    public class DeleteCategoryEndpoint : IEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
          app.MapDelete("/{id}", HandleAsync)
          .WithName("Categories: Delete")
          .WithSummary("Exclui uma categoria")
          .WithDescription("Exclui uma categoria")
          .WithOrder(3)
          .Produces<Response<Category?>>();

        private static async Task<IResult> HandleAsync(
            ICategoryHandler handler,
            long id)
        {

            var request = new DeleteCategoryRequest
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
