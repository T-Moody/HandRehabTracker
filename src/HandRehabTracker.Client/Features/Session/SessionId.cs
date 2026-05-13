namespace HandRehabTracker.Client.Features.Session;

public readonly record struct SessionId(Guid Value)
{
    public static SessionId New()
    {
        return new SessionId(Guid.NewGuid());
    }

    public static SessionId FromStorageString(string value)
    {
        if (Guid.TryParse(value, out Guid parsed))
        {
            return new SessionId(parsed);
        }

        return New();
    }

    public string ToStorageString()
    {
        return Value.ToString("N");
    }
}
