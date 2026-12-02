namespace Global;

public class ParlotJsonHandler : IParseJson
{
    public ParlotJsonHandler()
    {
    }
    public object? ParseJson(string json)
    {
        return Global.ParlotJsoncParser.ParseJson(json);
    }
    public object?[] ParseJsonSequence(string jsonSequenceString)
    {
        return Global.ParlotJsoncParser.ParseJsonSequence(jsonSequenceString);
    }
}
