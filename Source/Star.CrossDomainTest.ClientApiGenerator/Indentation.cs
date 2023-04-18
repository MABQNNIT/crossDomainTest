namespace Star.CrossDomainTest.ClientApiGenerator;

public class Indentation
{
    private readonly char _indentationCharacter;
    private int _indentationAmount;

    public Indentation(string indentationCharacter)
    {
        _indentationCharacter = char.Parse(indentationCharacter);
    }

    private string Indent => string.Empty.PadRight(_indentationAmount, _indentationCharacter);

    public static implicit operator string(Indentation i)
    {
        return i.Indent;
    }

    public void Increase()
    {
        _indentationAmount++;
    }

    public void Decrease()
    {
        if (_indentationAmount < 1) throw new InvalidOperationException("Indentation cannot be less than zero.");
        _indentationAmount--;
    }

    public void Reset()
    {
        _indentationAmount = 0;
    }

    public override string ToString()
    {
        return Indent;
    }
}