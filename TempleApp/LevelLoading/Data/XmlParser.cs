namespace TempleApp.LevelLoading.Data;

public sealed class XmlParser : IParserStrategy
{
    public TempleDto Parse(string input) => new(new List<RoomDto>(), new List<ConnectionDto>());
}
