using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JsonRoute;

public static class Extensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddJsonHeaderMatching()
        {
            services.TryAddEnumerable(ServiceDescriptor.Singleton<MatcherPolicy, JsonMatcherPolicy>());
            return services;
        }
    }
    
    extension(RouteEndpointBuilder builder)
    {
        public RouteEndpointBuilder RequireAcceptJsonHeader()
        {
            builder.Metadata.Add(JsonRoutingMetadata.RequireJson);
            return builder;
        }

        public RouteEndpointBuilder ForbidAcceptJsonHeader()
        {
            builder.Metadata.Add(JsonRoutingMetadata.ForbidJson);
            return builder;
        }
    }

    extension(Endpoint endpoint)
    {
        public bool ChecksAcceptJsonHeader() => endpoint.Metadata.GetMetadata<JsonRoutingMetadata>() is not null;
        
        public bool Allows(bool isJsonHeaderGiven) => endpoint.Metadata.GetMetadata<JsonRoutingMetadata>() switch
        {
            // metadata not set, so no restrictions
            null => true,

            // metadata is set, so it must match the request
            { } metadata => isJsonHeaderGiven == metadata.MatchJson
        };
    }
}