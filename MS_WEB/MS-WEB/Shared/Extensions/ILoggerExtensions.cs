using System.Runtime.CompilerServices;

namespace MS_WEB.Shared.Extensions
{
    public static class ILoggerExtensions
    {
        public static void WriteMethodStarted<T>(this ILogger<T> logger, string userName, [CallerMemberName] string methodName = "")
        {
            logger.LogInformation($"User:[{userName}] {methodName} started");
        }

        public static void WriteMethodFinished<T>(this ILogger<T> logger, string userName, [CallerMemberName] string methodName = "")
        {
            logger.LogInformation($"User:[{userName}] {methodName} finished");
        }

        public static void WriteExpectedExceptionOccured<T>(this ILogger<T> logger, Exception ex)
        {
            logger.LogWarning(ex, "Expected exception occured");
        }

        public static void WriteUnexpectedExceptionOccured<T>(this ILogger<T> logger, Exception ex)
        {
            logger.LogError(ex, "Unexpected exception occured");
        }

    }
}
