using System.Text;

namespace Star.CrossDomainTest.ClientApiGenerator;

public class IndentationStringBuilder
{
    private readonly StringBuilder _builder = new();
    private readonly Indentation _indentation;

    public IndentationStringBuilder(Indentation indentation)
    {
        _indentation = indentation;
    }

    public Indentation Indentation  => _indentation;

    public IndentationStringBuilder AppendLine(string? value)
    {
        _builder.AppendLine($"{_indentation.ToString()}{value}");
        return this;
    }

    public IndentationStringBuilder AppendLine()
    {
        _builder.AppendLine();
        return this;
    }


    public override string ToString()
    {
        return _builder.ToString();
    }
}