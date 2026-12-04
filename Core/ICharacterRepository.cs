using System.Text.Json;
namespace CharacterCatalog.Core;

public interface ICharacterRepository
{
    IReadOnlyList<Character> GetAll();
    Character? GetById(int id);
    Character Add(string name, string race, int level, string graphicUrl);
    void Refresh();   // "завантажити з сервера" (поки заглушка)
    void Save();
}

// Заглушка: тестові дані + збереження у JSON-файл.
public class StubCharacterRepository : ICharacterRepository
{
    private readonly string _path;
    private List<Character> _items = new();

    public StubCharacterRepository(string path = "characters.json")
    {
        _path = path;
        if (File.Exists(path))
            _items = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText(path)) ?? new();
        else Refresh();
    }

    public IReadOnlyList<Character> GetAll() => _items;
    public Character? GetById(int id) => _items.FirstOrDefault(c => c.Id == id);

    public Character Add(string name, string race, int level, string graphicUrl)
    {
        var c = new Character
        {
            Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1,
            Name = name, Race = race, Level = level, GraphicUrl = graphicUrl
        };
        _items.Add(c);
        return c;
    }

    public void Refresh()
    {
        _items = new List<Character>
        {
            new() { Id = 1, Name = "Арагорн", Race = "Людина", Level = 20, GraphicUrl = "https://example.com/aragorn.png" },
            new() { Id = 2, Name = "Леголас", Race = "Ельф",   Level = 18, GraphicUrl = "https://example.com/legolas.png" },
        };
    }

    public void Save() =>
        File.WriteAllText(_path, JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true }));
}
