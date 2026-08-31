using Proj_Dima.Api.Common.Api;
using Proj_Dima.Api.Endpoints.Categories;
using Proj_Dima.Api.Endpoints.Transactions;

namespace Proj_Dima.Api.Endpoints
{
    public static class Endpoint
    {
        //Método de Extensão
        public static void MapEndpoints(this WebApplication app)
        {
            var endpoints = app.MapGroup("");

            endpoints.MapGroup("v1/categories")
                .WithTags("Categories")
                // .RequireAuthorization()
                .MapEndpoint<CreateCategoryEndpoint>()
                .MapEndpoint<UpdateCategoryEndpoint>()
                .MapEndpoint<DeleteCategoryEndpoint>()
                .MapEndpoint<GetCategoryByIdEndpoint>()
                .MapEndpoint<GetAllCategoriesEndpoint>();


            endpoints.MapGroup("v1/transactions")
               .WithTags("transactions")
               // .RequireAuthorization()
               .MapEndpoint<CreateTransactionEndpoint>()
               .MapEndpoint<UpdateTransactionEndpoint>()
               .MapEndpoint<DeleteTransactionEndpoint>()
               .MapEndpoint<GetTransactionByIdEndpoint>()
               .MapEndpoint<GetTrasactionsByPeriodEndpoint>();
        }

        private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app)
            where TEndpoint : IEndpoint
        {
            TEndpoint.Map(app);
            return app;
        }
    }
}
