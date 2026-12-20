namespace API {
    /// <summary>
    /// Rejects browser requests from foreign origins. CORS only stops other sites from reading responses:
    /// they could still send body-less POSTs (wake, delete) and open the SignalR WebSocket.
    /// Requests without an Origin header (curl, scripts) are not affected.
    /// </summary>
    public static class OriginGuard {
        public static IApplicationBuilder UseOriginGuard(this IApplicationBuilder app, string frontendUrl) {
            var frontendOrigin = frontendUrl.TrimEnd('/');
            return app.Use(async (context, next) => {
                if (IsProtected(context.Request) && !IsAllowed(context.Request, frontendOrigin)) {
                    await Results.Problem(
                        title: "Cross-origin request rejected.",
                        detail: "If LANdalf runs behind a reverse proxy, forward the original Host header or set Cors__FrontendUrl to the address shown in the browser.",
                        statusCode: StatusCodes.Status403Forbidden).ExecuteAsync(context);
                    return;
                }
                await next(context);
            });
        }

        private static bool IsProtected(HttpRequest request) =>
            request.Path.StartsWithSegments("/hubs")
            || !(HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method));

        private static bool IsAllowed(HttpRequest request, string frontendOrigin) {
            var origin = request.Headers.Origin.ToString();
            if (origin.Length == 0 || origin.Equals(frontendOrigin, StringComparison.OrdinalIgnoreCase)) {
                return true;
            }
            // Scheme is ignored on purpose: TLS may be terminated by a proxy in front of nginx.
            return Uri.TryCreate(origin, UriKind.Absolute, out var uri)
                && uri.Authority.Equals(request.Host.Value, StringComparison.OrdinalIgnoreCase);
        }
    }
}
