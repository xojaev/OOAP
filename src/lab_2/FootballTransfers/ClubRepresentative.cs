namespace FootballTransfers;

public class ClubRepresentative : Person
{
    public Club Club { get; }

    public ClubRepresentative(Guid id, string name, Club club) : base(id, name)
    {
        Club = club ?? throw new ArgumentNullException(nameof(club));
    }

    public override string GetRole() => "Club representative";
}
