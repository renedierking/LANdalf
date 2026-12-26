namespace API {
    /// <summary>
    /// Serves the UI from wwwroot. Only the all-in-one image has one (see /Dockerfile).
    /// Otherwise nginx serves the UI, so keep the rules here in step with src/UI/nginx.conf.
    /// </summary>
    public static class UiHosting {
        public static WebApplication UseUi(this WebApplication app) {
            if (!app.Environment.WebRootFileProvider.GetFileInfo("index.html").Exists) {
                return app;
            }

            app.Use((context, next) => {
                var headers = context.Response.Headers;
                headers.CacheControl = "no-cache";
                headers.XContentTypeOptions = "nosniff";
                headers["Referrer-Policy"] = "same-origin";
                headers.ContentSecurityPolicy = "frame-ancestors 'none'";
                return next(context);
            });

            var files = new StaticFileOptions {
                OnPrepareResponse = file => {
                    // Only files with a content hash in their name may be cached without asking
                    if (file.Context.Request.Path.StartsWithSegments("/_app/immutable")) {
                        file.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
                    }
                }
            };
            app.UseDefaultFiles();
            app.UseStaticFiles(files);

            // Client-side routes get the app page. Unknown API paths and missing files stay a 404.
            app.MapFallbackToFile("{*path:nonfile:regex(^(?!(api|hubs)(/|$)))}", "index.html", files);
            return app;
        }
    }
}
