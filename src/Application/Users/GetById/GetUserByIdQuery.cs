/*
 * -----------------------------------------------------------
 * File:     GetUserByIdQuery.cs
 * Purpose:  Query for retrieving a user by ID.
 * Author:   Prashan Samarathunge
 * Date:     05-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Users.GetById;

public sealed record GetUserByIdQuery(ObjectId UserId) : IQuery<UserResponse>;
