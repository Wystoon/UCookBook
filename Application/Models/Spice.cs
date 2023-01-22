using Application.Models.Interfaces;

namespace Application.Models;

public class Spice : IRecipeContent
{
    private readonly string? _spiceName;
    private readonly long _spiceWeight;

    public Spice(string? spiceName, long spiceWeight)
    {
        _spiceName = spiceName;
        _spiceWeight = spiceWeight;
    }

    public string? GetName()
    {
        return _spiceName;
    }

    public long GetWeight()
    {
        return _spiceWeight;
    }

    public string GetNameAndWeightString()
    {
        return $"{GetWeight()} of {GetName()}";
    }
}