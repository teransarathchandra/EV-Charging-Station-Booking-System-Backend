/*
 * -----------------------------------------------------------
 * File:     SignInWithGoogleCommand.cs
 * Purpose:  Command for Google OAuth authentication.
 * Author:   Prashan Samarathunge
 * Date:     23-SEP-2025
 * Version:  1.0.0
 * -----------------------------------------------------------
 */

using Application.Abstractions.Messaging;

namespace Application.Auth.SignInWithGoogle;

public sealed record SignInWithGoogleCommand(string IdToken) : ICommand<AuthTokenResponse>;
