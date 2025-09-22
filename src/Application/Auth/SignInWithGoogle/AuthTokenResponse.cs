using MongoDB.Bson;

namespace Application.Auth.SignInWithGoogle;

public sealed record AuthTokenResponse
{
    public string AccessToken { get; init; } = string.Empty;
    
    public int ExpiresInSeconds { get; init; }
    
    public string TokenType { get; init; } = "Bearer";
    
    public UserInfo User { get; init; } = new();

    public sealed record UserInfo
    {
        public ObjectId Id { get; init; }
        
        public string FirstName { get; init; } = string.Empty;
        
        public string LastName { get; init; } = string.Empty;
        
        public string Email { get; init; } = string.Empty;
        
        public List<string> Roles { get; init; } = [];
        
        public string PictureUrl { get; init; } = string.Empty;
    }
}