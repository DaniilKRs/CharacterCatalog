namespace CharacterCatalog.Core;

public class Character : IRenderable
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Race { get; set; } = "";
    public int Level { get; set; } = 1;
    public string GraphicUrl { get; set; } = "";

    public void Render(IRenderer r)
    {
        r.Title($"#{Id} {Name}");
        r.Field("Раса", Race);
        r.Field("Рівень", Level.ToString());
        r.Link("Графіка", GraphicUrl);
    }
}
