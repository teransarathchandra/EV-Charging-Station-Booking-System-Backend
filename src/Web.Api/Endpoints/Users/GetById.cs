/*
 * -----------------------------------------------------------
 * File:     GetById.cs
 * Purpose:  Handles HTTP requests for retrieving a user by ID.
 * Author:   Prashan Samarathunge
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using Application.Users.GetById;
using MongoDB.Bson;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Users;

// Maps the endpoint for retrieving an entity by its ID

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users/{userId}", async (
            Guid userId,
            IQueryHandler<GetUserByIdQuery, UserResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetUserByIdQuery(new ObjectId(userId.ToByteArray()));

            Result<UserResponse> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users)
        .WithName("GetUserById")
        .WithSummary("Get user by ID")
        .WithDescription("Retrieves a specific administrative user by their unique identifier")
        .Produces<UserResponse>()
        .Produces<Error>(400)
        .Produces(401)
        .Produces(403)
        .Produces(404)
        .HasPermission(Permissions.UsersAccess);
    }
}
