using JsonRoute;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.Extensions.Primitives;

namespace Samples.MinimalWebApi.Endpoints;

public class JsonEndpointDatasource : EndpointDataSource
{
    public override IChangeToken GetChangeToken() => new CancellationChangeToken(CancellationToken.None);

    private readonly List<Endpoint> _endpoints = [];
    public override IReadOnlyList<Endpoint> Endpoints => _endpoints;

    public JsonEndpointDatasource()
    {
        var pattern = RoutePatternFactory.Parse("/{name}");
        _endpoints.Add(CreateJsonEndpoint(pattern));
    }

    private Endpoint CreateJsonEndpoint(RoutePattern pattern)
    {
        var builder = new RouteEndpointBuilder(HelloFromJsonHandler, pattern, 1);
        builder.RequireAcceptJsonHeader();
        builder.DisplayName = "hello-from-json";
        return builder.Build();
    }

    private static Task HelloFromJsonHandler(HttpContext context)
    {
        var name = context.Request.RouteValues["name"] ?? "World";
        context.Response.ContentType = "application/json";
        var result = Results.Json(new { message = $"Hello from JSON, {name}!" });
        return result.ExecuteAsync(context);
    }
}