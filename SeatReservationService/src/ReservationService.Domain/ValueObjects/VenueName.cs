using CSharpFunctionalExtensions;

namespace ReservationService.Domain.ValueObjects;

public class VenueName : ComparableValueObject
{
    private VenueName(string name, string prefix)
    {
        Name = name;
        Prefix = prefix;
    }

    public string Name { get; }

    public string Prefix { get; }

    public static Result<VenueName, Error> CreateWithoutPrefix(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation(
                "venue.name.or.prefix",
                "Venue name and prefix cannot be empty", null);
    
        if (name.Length > LengthConstants.Length50)
            return Error.Validation(
                "venue.prefix",
                $"Venue prefix cannot be longer than {LengthConstants.Length50} characters", null);
    
        return new VenueName(name, string.Empty);
    }
    
    public static Result<VenueName, Error> Create(string name, string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix) || string.IsNullOrWhiteSpace(name))
            return Error.Validation(
                "venue.name.or.prefix",
                "Venue name and prefix cannot be empty", null);

        if (prefix.Length > LengthConstants.Length50 || name.Length > LengthConstants.Length50)
            return Error.Validation(
                "venue.prefix",
                $"Venue prefix cannot be longer than {LengthConstants.Length50} characters", null);

        return new VenueName(name, prefix);
    }

    public override string ToString() => $"{Prefix}-{Name}";

    protected override IEnumerable<IComparable> GetComparableEqualityComponents()
    {
        yield return Name;
        yield return Prefix;
    }
}