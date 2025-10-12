namespace ReservationService.Domain;

public class User
{
    public User(IEnumerable<SocialNetwork> socials)
    {
    }

    // EF Core
    private User()
    {
    }

    public Guid Id { get; set; }

    public Details Details { get; set; }
}

public record Details
{
    public Details()
    {

    }

    public string Description { get; set; }

    public string FIO { get; set; }

    public IReadOnlyList<SocialNetwork> Socials { get; set; }
}

public record SocialNetwork
{
    public SocialNetwork()
    {

    }

    public string Name { get; init; }

    public string Url { get; init; }
}