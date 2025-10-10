/*
 * -----------------------------------------------------------
 * File:     LoginEVOwnerResponse.cs
 * Purpose:  Response model for EV owner authentication containing token and NIC.
 * Author:   Dulanga Wimalagunasekara
 * Date:     03-OCT-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Application.EVOwners.Login;

public sealed record LoginEVOwnerResponse
{
    public string AccessToken { get; init; } = string.Empty;
    
    public string NIC { get; init; } = string.Empty;
}