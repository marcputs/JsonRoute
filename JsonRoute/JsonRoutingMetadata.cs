namespace JsonRoute;

internal class JsonRoutingMetadata
{
    public static readonly JsonRoutingMetadata RequireJson = new(true);
    public static readonly JsonRoutingMetadata ForbidJson = new(false);

    public bool MatchJson { get; }

    private JsonRoutingMetadata(bool matchJson)
    {
        MatchJson = matchJson;
    }
}