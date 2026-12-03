using Core.Text.Factories;

namespace Core.Text;

public class TextBuilder
{
    private readonly RootText _root = new();
    private ContainerText _currentContainer;
    private readonly Stack<ContainerText> _containerStack = new();
    private readonly ITextElementFactory _factory;

    public TextBuilder(ITextElementFactory? factory = null)
    {
        _factory = factory ?? new MarkdownTextFactory();
        _currentContainer = _root;
    }

    public TextBuilder AddParagraph(string name, string content)
    {
        _currentContainer.Add(_factory.CreateParagraph(name, content));
        return this;
    }

    public TextBuilder AddLink(string name, string text, string url)
    {
        _currentContainer.Add(_factory.CreateLink(name, text, url));
        return this;
    }

    public TextBuilder AddImage(string name, string altText, string sourceUrl)
    {
        _currentContainer.Add(_factory.CreateImage(name, altText, sourceUrl));
        return this;
    }

    public TextBuilder BeginSection(string title, int rank = 0)
    {
        var section = _factory.CreateHeader(title, rank);
        _currentContainer.Add(section);
        _containerStack.Push(_currentContainer);
        _currentContainer = section;
        return this;
    }

    public TextBuilder EndSection()
    {
        if (_containerStack.Count > 0)
        {
            _currentContainer = _containerStack.Pop();
        }
        return this;
    }

    public RootText Build() => _root;
}