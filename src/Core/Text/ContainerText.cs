using System.Text;

namespace Core.Text;

public abstract class ContainerText : TextNode
{
    protected readonly List<IText> _children = new();

    public IReadOnlyList<IText> Children => _children.AsReadOnly();

    protected ContainerText(string name, string? id = null) : base(name, id)
    {
    }

    public virtual void Add(IText item)
    {
        if (item != null)
        {
            item.Parent = this;
            _children.Add(item);
        }
    }

    public virtual bool Remove(IText item)
    {
        if (_children.Remove(item))
        {
            item.Parent = null;
            return true;
        }
        return false;
    }

    public virtual bool RemoveByName(string name)
    {
        var target = _children.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        return target != null && Remove(target);
    }

    public virtual void Clear()
    {
        foreach (var c in _children)
        {
            c.Parent = null;
        }
        _children.Clear();
    }
}