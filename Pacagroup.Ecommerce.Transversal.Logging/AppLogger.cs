using Microsoft.Extensions.Logging;

namespace Pacagroup.Ecommerce.Transversal.Logging
{
    public class AppLogger<T> : IAppLogger<T>
    {
        private readonly ILogger<T> _looger;

        public AppLogger(ILogger<T> looger)
        {
            _looger = looger;
        }

        public void LogDebug(string message, params object[] args)
        {
            _looger.LogDebug(message, args);
        }

        public void LogError(string message, params object[] args)
        {
            _looger.LogError(message, args);
        }

        public void LogError(Exception ex, string message, params object[] args)
        {
            _looger.LogError(ex, message, args);
        }

        public void LogInformation(string message, params object[] args)
        {
            _looger.LogInformation(message, args);
        }

        public void LogWarning(string message, params object[] args)
        {
            _looger.LogWarning(message, args);
        }
    }
}
