/*
 * -----------------------------------------------------------
 * File:     AuthTokenResponse.cs
 * Purpose:  Response model for authentication token data transfer.
 * Author:   Prashan Samarathunge
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

namespace Application.Auth.SignInWithGoogle;

public sealed record AuthTokenResponse
{
    public string AccessToken { get; init; } = string.Empty;
    
    public int ExpiresInSeconds { get; init; }
    
    public string TokenType { get; init; } = "Bearer";
    
    public UserInfo User { get; init; } = new();

    public sealed record UserInfo
    {
        public string Id { get; init; } = string.Empty;
        
        public string FirstName { get; init; } = string.Empty;
        
        public string LastName { get; init; } = string.Empty;
        
        public string Email { get; init; } = string.Empty;
        
        public string Role { get; init; } = string.Empty;
        
        public string PictureUrl { get; init; } = string.Empty;
    }
}
