using Proj_Dima.Api.Common.Api;
using Proj_Dima.Core.Handlers;
using Proj_Dima.Core.Models;
using Proj_Dima.Core.Requests.Categories;
using Proj_Dima.Core.Responses;

namespace Proj_Dima.Api.Endpoints.Categories
{
    public class UpdateCategoryEndpoint : IEndpoint
    {
        public static void Map(IEndpointRouteBuilder app) =>
           app.MapPut("/{id}", HandleAsync)
           .WithName("Categories: Update")
           .WithSummary("Atualiza uma categoria")
           .WithDescription("Atualiza uma categoria")
           .WithOrder(2)
           .Produces<Response<Category?>>();

        private static async Task<IResult> HandleAsync(
            ICategoryHandler handler,
            UpdateCategoryRequest request,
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
