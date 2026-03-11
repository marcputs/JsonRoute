using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.Net.Http.Headers;

namespace JsonRoute;

public class JsonMatcherPolicy : MatcherPolicy, IEndpointSelectorPolicy
{
    public override int Order => 1000;

    public bool AppliesToEndpoints(IReadOnlyList<Endpoint> endpoints)
    {
        return endpoints.Any(e => e.ChecksAcceptJsonHeader());
    }

    public Task ApplyAsync(HttpContext httpContext, CandidateSet candidates)
    {
        var requestHasAcceptJsonHeader = HasAcceptJsonHeader(httpContext.Request);

        for (var i = 0; i < candidates.Count; i++)
        {
            if (!candidates.IsValidCandidate(i))
            {
                continue;
            }

            if (!candidates[i].Endpoint.Allows(requestHasAcceptJsonHeader))
            {
                candidates.SetValidity(i, false);
            }
        }

        return Task.CompletedTask;
    }

    private static bool HasAcceptJsonHeader(HttpRequest request)
    {
        return IsApplicationJson(request.GetTypedHeaders().Accept);
    }

    private static bool IsApplicationJson(IList<MediaTypeHeaderValue>? acceptHeaders) => acceptHeaders switch
    {
        null or { Count: 0 } => false,
        _ => acceptHeaders.Any(IsApplicationJson)
    };

    private static bool IsApplicationJson(MediaTypeHeaderValue header)
    {
        return header.MediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase);
    }
}