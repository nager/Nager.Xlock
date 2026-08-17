using Microsoft.Extensions.Logging;

namespace Nager.Xlock.UnitTest
{
    public class LoggingHandler : DelegatingHandler
    {
        private readonly ILogger _logger;

        public LoggingHandler(
            ILogger logger,
            HttpMessageHandler innerHandler)
            : base(innerHandler)
        {
            this._logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            this._logger.LogDebug($"{nameof(SendAsync)} - Request {request}");
            if (request.Content != null)
            {
                var requestContent = await request.Content.ReadAsStringAsync(cancellationToken);
                this._logger.LogDebug($"{nameof(SendAsync)} - Request Content {requestContent}");
            }

            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

            this._logger.LogDebug($"{nameof(SendAsync)} - Response {response}");
            if (response.Content != null)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                this._logger.LogDebug($"{nameof(SendAsync)} - Response Content {responseContent}");
            }

            return response;
        }
    }
}
