using System.Security.Cryptography;
using System.Text;

namespace Yr.Receipt.Api;

public class StaticTokenFilter(string expectedToken) : IEndpointFilter
{
    public ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (!TryGetPresentedToken(context.HttpContext, out var presented) ||
            !FixedTimeEquals(presented, expectedToken))
            // 401 Unauthorized
            return new(Results.Unauthorized());

        return next(context);
    }

    private static bool TryGetPresentedToken(HttpContext http, out string token)
    {
        token = string.Empty;

        // 1) Authorization: Bearer <token>
        if (http.Request.Headers.TryGetValue("Authorization", out var auth))
        {
            const string prefix = "Bearer ";
            var value = auth.ToString();
            if (value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                var candidate = value[prefix.Length..]
                    .Trim();
                if (!string.IsNullOrEmpty(candidate))
                {
                    token = candidate;
                    return true;
                }
            }
        }

        // 2) X-Api-Token: <token>
        if (http.Request.Headers.TryGetValue("X-Api-Token", out var header) &&
            !string.IsNullOrWhiteSpace(header))
        {
            token = header.ToString();
            return true;
        }

        // 3) Optional: token query parameter (?token=<token>)
        if (http.Request.Query.TryGetValue("token", out var q) &&
            !string.IsNullOrWhiteSpace(q))
        {
            token = q.ToString();
            return true;
        }

        return false;
    }

    private static bool FixedTimeEquals(string a, string b)
    {
        // Constant-time comparison to avoid leaking timing info
        var ab = Encoding.UTF8.GetBytes(a);
        var bb = Encoding.UTF8.GetBytes(b);
        return ab.Length == bb.Length &&
               CryptographicOperations.FixedTimeEquals(ab, bb);
    }
}