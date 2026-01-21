using System;
using Microsoft.Extensions.Logging;

namespace AuthService2024047.Application.Extensions;

public static partial class LoggerExtensions
{
    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "User {Username} registered successfully.")]
    public static partial void LogUserRegister(this ILogger logger, string username);

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Information,
        Message = "User login successfully.")]
    public static partial void LogUserLoggedIn(this ILogger logger);

    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Warning,
        Message = "Failed login attemp")]
    public static partial void LogFailedLoginAttemp(this ILogger logger);
    
    [LoggerMessage(
        EventId = 1004,
        Level = LogLevel.Warning,
        Message = "Registration rejected: Email already exists")]
    public static partial void LogRegisterWhitExistingEmail(this ILogger logger);
    
    [LoggerMessage(
        EventId = 1005,
        Level = LogLevel.Warning,
        Message = "Registration rejected: Username already exists")]
    public static partial void LogRegisterWhitExistingUsername(this ILogger logger);

    [LoggerMessage(
        EventId = 1006,
        Level = LogLevel.Error,
        Message = "Error uploading profile image")]
    public static partial void LogImageUploadError(this ILogger logger);

}