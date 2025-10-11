/*
 * -----------------------------------------------------------
 * File:     LoginEVOwnerCommand.cs
 * Purpose:  Command for EV owner authentication and login.
 * Author:   Dulanga Wimalagunasekara
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.EVOwners.Login;

public sealed record LoginEVOwnerCommand(string Email, string Password) : ICommand<LoginEVOwnerResponse>;
