namespace CharacterCatalog.Core;

// Інтерфейс, який реалізує CLI-модуль (варіант 2 з методички):
// внутрішні класи лише описують ЩО показати, а не ЯК.
public interface IRenderer
{
    void Title(string text);
    void Field(string name, string value);
    void Link(string label, string url);
    void Separator();
}

public interface IRenderable
{
    void Render(IRenderer renderer);
}
