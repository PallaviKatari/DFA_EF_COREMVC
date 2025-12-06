using System.Diagnostics;
using System.Text;

namespace DFA_EF_COREMVC.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            var request = context.Request;

            // Read small request bodies safely (don't log huge/sensitive payloads in production)
            string requestBody = string.Empty;
            if (request.ContentLength > 0 && request.Body.CanSeek == false)
            {
                request.EnableBuffering();
            }
            if (request.Body.CanSeek)
            {
                request.Body.Position = 0;
                using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                requestBody = await reader.ReadToEndAsync();
                request.Body.Position = 0;
            }

            _logger.LogInformation("HTTP {Method} {Path} QueryString:{Query} Body:{Body}",
                request.Method, request.Path, request.QueryString, Truncate(requestBody, 1000));

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception for {Path}", request.Path);
                throw;
            }
            finally
            {
                sw.Stop();
                _logger.LogInformation("HTTP {Method} {Path} responded {StatusCode} in {Elapsed}ms",
                    request.Method, request.Path, context.Response?.StatusCode, sw.ElapsedMilliseconds);
            }
        }

        private static string Truncate(string? s, int max) => string.IsNullOrEmpty(s) ? "" : (s!.Length <= max ? s : s.Substring(0, max) + "...");
    }
}
