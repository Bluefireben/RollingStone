using System;

public enum Universe
{
    Clouds,
    Water,
    Fire
}

public static class UniverseExtensions
{
    public static string ConvertToTag(this Universe universe)
    {
        return universe switch
        {
            Universe.Clouds => "clouds",
            Universe.Water => "water",
            Universe.Fire => "fire",
            _ => throw new ArgumentException("Invalid enum used for conversion to tag: " + universe)
        };
    }

    public static Universe Next(this Universe universe)
    {
        return (Universe) (((int) universe + 1) % 3);
    }
    
    public static Universe Previous(this Universe universe)
    {
        return (Universe) (((int) universe - 1) % 3);
    }
}