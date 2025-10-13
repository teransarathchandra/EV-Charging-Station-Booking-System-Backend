/*
 * -----------------------------------------------------------
 * File:     RegisterStationOperatorCommand.cs
 * Purpose:  Command for registering new station operators.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;
using MongoDB.Bson;

namespace Application.Users.RegisterStationOperator;

public sealed record RegisterStationOperatorCommand(string Email, string FirstName, string LastName, string Password)
    : ICommand<ObjectId>;
