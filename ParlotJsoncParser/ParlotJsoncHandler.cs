namespace Global;

public class ParlotJsonHandler : IParseJson
{
    public ParlotJsonHandler()
    {
    }
    public object? ParseJson(string json)
    {
        return Global.MyParlotJsoncParser.ParseValue(json);
    }
    public object?[] ParseJsonSequence(string jsonSequenceString)
    {
        return Global.MyParlotJsoncParser.ParseSequence(jsonSequenceString);
    }
}
