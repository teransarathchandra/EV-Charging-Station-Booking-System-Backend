/*
 * -----------------------------------------------------------
 * File:     GetAll.cs
 * Purpose:  Handles HTTP requests for retrieving all users.
 * Author:   Prashan Samarathunge
 * Date:     25-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.GetAll;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

// Maps the endpoint for retrieving all items to the application's route builder

internal sealed class GetAll : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users", async (
            IQueryHandler<GetAllUsersQuery, PaginatedUserResponse> handler,
            int page = 1,
            int pageSize = 10,
            string? search = null,
            string? role = null,
            bool? isActive = null,
            string? sortBy = null,
            string? sortOrder = "asc",
            CancellationToken cancellationToken = default) =>
        {
            var query = new GetAllUsersQuery(page, pageSize, search, role, isActive, sortBy, sortOrder);
            
            Result<PaginatedUserResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users)
        .WithName("GetAllUsers")
        .WithSummary("Get all users with pagination, search, and filtering")
        .WithDescription("Returns a paginated list of users with support for search by name/email, role filtering, active status filtering, and sorting")
        .Produces<PaginatedUserResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .HasPermission(Permissions.UsersAccess);
    }
}
