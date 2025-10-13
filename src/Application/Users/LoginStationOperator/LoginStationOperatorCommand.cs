/*
 * -----------------------------------------------------------
 * File:     LoginStationOperatorCommand.cs
 * Purpose:  Command for station operator authentication and login.
 * Author:   Prashan Samarathunge
 * Date:     28-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Users.LoginStationOperator;

public sealed record LoginStationOperatorCommand(string Email, string Password) : ICommand<string>;
