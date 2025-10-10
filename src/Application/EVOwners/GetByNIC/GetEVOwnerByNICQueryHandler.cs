/*
 * -----------------------------------------------------------
 * File:     GetEVOwnerByNICQueryHandler.cs
 * Purpose:  Handles queries for retrieving an EV owner by NIC.
 * Author:   Dulanga Wimalagunasekara
 * Date:     04-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.EVOwners.GetById;
using Domain.EVOwners;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.EVOwners.GetByNIC;

// Handles queries to retrieve EV owner information by NIC from the database

internal sealed class GetEvOwnerByNicQueryHandler(IApplicationDbContext context) 
    : IQueryHandler<GetEvOwnerByNicQuery, EVOwnerResponse>
{
    // Handles the query to retrieve an EV owner by NIC asynchronously and returns the result.
    public async Task<Result<EVOwnerResponse>> Handle(GetEvOwnerByNicQuery query, CancellationToken cancellationToken)
    {
        // Asynchronously retrieves a single EVOwner entity matching the specified condition without tracking.
        EVOwner? evOwner = await context.EVOwners
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.NIC == query.NIC, cancellationToken);

        // Checks if the event owner is null before proceeding

        if (evOwner is null)
        {
            return Result.Failure<EVOwnerResponse>(EVOwnerErrors.NotFoundByNIC(query.NIC));
        }

        var response = new EVOwnerResponse
        {
            NIC = evOwner.NIC,
            FirstName = evOwner.FirstName,
            LastName = evOwner.LastName,
            Email = evOwner.Email,
            PhoneNumber = evOwner.PhoneNumber,
            IsActive = evOwner.IsActive,
            CreatedDate = evOwner.CreatedDate,
            DeactivatedDate = evOwner.DeactivatedDate,
            DeactivatedBy = evOwner.DeactivatedBy,
            FullName = evOwner.FullName,
            IsProfileComplete = evOwner.IsProfileComplete()
        };

        return Result.Success(response);
    }
}
