/*
 * -----------------------------------------------------------
 * File:     RegisterUserCommand.cs
 * Purpose:  Command for registering new users.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Users.Register;

public sealed record RegisterUserCommand(string Email, string FirstName, string LastName, string Password)
    : ICommand<ObjectId>;
