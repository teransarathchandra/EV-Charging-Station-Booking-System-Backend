using Application.Abstractions.Messaging;

namespace Application.EVOwners.ChangePassword;

public sealed record ChangePasswordCommand(
    string NIC,
    string CurrentPassword,
    string NewPassword) : ICommand;

