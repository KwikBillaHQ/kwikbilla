using KwikBilla.Api.Extensions;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Items;
using KwikBilla.Application.Items.CreateItem;
using KwikBilla.Application.Items.GetItems;
using KwikBilla.Application.Items.UpdateItem;
using KwikBilla.Application.Items.UploadItemImage;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace KwikBilla.Api.Endpoints.V1
{
    public static class CatalogueEndpoints
    {
        public static IEndpointRouteBuilder MapCatalogueV1(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/catalogue").WithTags("Catalogue")
                .MapToApiVersion(1)
                .RequireAccessToken(AccessTokenType.Catalogue);

            group.MapPost("/items", async (CreateItemCommand command, HttpContext http,
                [FromServices] IHandler<CreateItemCommand, ApiResponse<Guid>> handler,
                CancellationToken ct) =>
                TypedResults.Ok(await handler.Handle(
                    command with { MerchantId = MerchantId(http) }, ct)));

            group.MapPost("/items/{id:guid}/image", async (Guid id, IFormFile file, HttpContext http,
                [FromServices] IHandler<UploadItemImageCommand, ApiResponse<string>> handler,
                CancellationToken ct) =>
            {
                if (file.Length > 2 * 1024 * 1024)
                    throw new DomainException("Image must be 2 MB or smaller");

                using var buffer = new MemoryStream();
                await file.CopyToAsync(buffer, ct);

                return TypedResults.Ok(await handler.Handle(
                    new(MerchantId(http), id, buffer.ToArray()), ct));
            })
            .DisableAntiforgery();

            group.MapGet("/items", async (HttpContext http,
                [FromServices] IHandler<GetItemsQuery, PagedResult<ItemDto>> handler,
                CancellationToken ct, int page = 1) =>
                TypedResults.Ok(await handler.Handle(new(MerchantId(http), page), ct)));

            group.MapPut("/items/{id:guid}", async (Guid id, UpdateItemCommand command, HttpContext http,
                [FromServices] IHandler<UpdateItemCommand, ApiResponse<Guid>> handler,
                CancellationToken ct) =>
                TypedResults.Ok(await handler.Handle(
                    command with { ItemId = id, MerchantId = MerchantId(http) }, ct)));

            return app;
        }

        static Guid MerchantId(HttpContext http) =>
            ((AccessToken)http.Items[nameof(AccessToken)]!).ReferenceId;
    }
}
