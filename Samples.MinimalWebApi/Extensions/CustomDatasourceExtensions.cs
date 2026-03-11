using Samples.MinimalWebApi.Endpoints;

namespace Samples.MinimalWebApi.Extensions;

public static class CustomDatasourceExtensions
{
    extension(IEndpointRouteBuilder app)
    {
        public void AddMyCustomDatasource()
        {
            app.DataSources.Add(new HtmlEndpointDatasource());
            app.DataSources.Add(new JsonEndpointDatasource());
        }
    }
}