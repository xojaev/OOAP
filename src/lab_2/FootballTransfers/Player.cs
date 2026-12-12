using System.Text.Json.Serialization;

namespace FootballTransfers;

public class Player : Person
{
    private readonly Club? currentClub;
    public Club? CurrentClub => currentClub;
    private readonly Contract? contract;
    public Contract? CurrentContract => contract;
    private readonly decimal marketValue;
    public decimal MarketValue => marketValue;
    public bool HasAcceptedTerms { get; private set; }

    public Player(string name, Club? currentClub, Contract? currentContract, decimal marketValue)
        : this(Guid.NewGuid(), name, currentClub, currentContract, marketValue, false) { }

    [JsonConstructor]
    public Player(Guid id, string name, Club? currentClub, Contract? currentContract,
        decimal marketValue, bool hasAcceptedTerms) : base(id, name)
    {
        if (marketValue < 0) throw new ArgumentOutOfRangeException(nameof(marketValue));

        this.currentClub = currentClub;
        this.contract = currentContract;
        this.marketValue = marketValue;
        HasAcceptedTerms = hasAcceptedTerms;
    }

    public void AcceptTerms(Club buyingClub, decimal price)
    {
        ArgumentNullException.ThrowIfNull(buyingClub);
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));

        HasAcceptedTerms = true;
    }

    public override string GetRole() => "Player";
}
