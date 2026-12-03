using System.Text.Json;
using Core.Text;
using Core.Models;

namespace Infra.Data;

public class JsonTextRepository : ITextRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public void Save(RootText document, string filePath)
    {
        var rootModel = MapToModel(document);
        var docModel = new DocumentModel("DocumentExport", rootModel);

        string json = JsonSerializer.Serialize(docModel, Options);
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.WriteAllText(filePath, json);
    }

    public RootText Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл документа не знайдено: {filePath}");
        }

        string json = File.ReadAllText(filePath);
        var docModel = JsonSerializer.Deserialize<DocumentModel>(json, Options);
        var root = new RootText();

        if (docModel?.Root?.Children != null)
        {
            foreach (var childModel in docModel.Root.Children)
            {
                var node = MapFromModel(childModel);
                if (node != null) root.Add(node);
            }
        }

        return root;
    }

    private TextNodeModel MapToModel(IText node)
    {
        if (node is RootText root)
        {
            return new TextNodeModel("root", root.Name, root.Id, null, null, null,
                root.Children.Select(MapToModel).ToList());
        }
        if (node is HeaderText header)
        {
            return new TextNodeModel("header", header.Title, header.Id, null, header.Rank, null,
                header.Children.Select(MapToModel).ToList());
        }
        if (node is ParagraphText p)
        {
            return new TextNodeModel("paragraph", p.Name, p.Id, p.Content, null, null, null);
        }
        if (node is LinkText link)
        {
            return new TextNodeModel("link", link.Name, link.Id, link.Content, null, link.Url, null);
        }
        if (node is ImageText img)
        {
            return new TextNodeModel("image", img.Name, img.Id, img.Content, null, img.SourceUrl, null);
        }

        return new TextNodeModel("unknown", node.Name, node.Id, null, null, null, null);
    }

    private IText? MapFromModel(TextNodeModel m)
    {
        switch (m.Type)
        {
            case "header":
                var h = new HeaderText(m.Name, m.Rank ?? 0, m.Id);
                if (m.Children != null)
                {
                    foreach (var c in m.Children)
                    {
                        var child = MapFromModel(c);
                        if (child != null) h.Add(child);
                    }
                }
                return h;

            case "paragraph":
                return new ParagraphText(m.Name, m.Content ?? "", m.Id);

            case "link":
                return new LinkText(m.Name, m.Content ?? "", m.Url ?? "", m.Id);

            case "image":
                return new ImageText(m.Name, m.Content ?? "", m.Url ?? "", m.Id);

            default:
                return null;
        }
    }
}