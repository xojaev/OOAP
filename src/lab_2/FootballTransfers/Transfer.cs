using System.Text.Json.Serialization;

namespace FootballTransfers;

public class Transfer
{
    public Guid Id { get; }
    private readonly Player player;
    public Player Player => player;
    private readonly Club? sellingClub;
    public Club? SellingClub => sellingClub;
    private readonly Club buyingClub;
    public Club BuyingClub => buyingClub;
    private readonly decimal price;
    public decimal Price => price;
    private TransferStatus status;
    public TransferStatus Status => status;
    private readonly TransferWindow window;
    public TransferWindow Window => window;
    private readonly DateTime date;
    public DateTime Date => date;

    public Transfer(Player player, Club? sellingClub, Club buyingClub, decimal price,
        DateTime date, TransferWindow window)
        : this(Guid.NewGuid(), player, sellingClub, buyingClub, price,
            TransferStatus.PendingApproval, window, date) { }

    [JsonConstructor]
    public Transfer(Guid id, Player player, Club? sellingClub, Club buyingClub, decimal price,
        TransferStatus status, TransferWindow window, DateTime date)
    {
        if (id == Guid.Empty) throw new ArgumentException("Transfer ID cannot be empty.", nameof(id));
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));

        Id = id;
        this.player = player ?? throw new ArgumentNullException(nameof(player));
        this.sellingClub = sellingClub;
        this.buyingClub = buyingClub ?? throw new ArgumentNullException(nameof(buyingClub));
        this.price = price;
        this.status = status;
        this.window = window ?? throw new ArgumentNullException(nameof(window));
        this.date = date;
    }

    public bool SetStatus(TransferStatus status)
    {
        if (Status != TransferStatus.PendingApproval || status == TransferStatus.PendingApproval)
            return false;

        this.status = status;
        return true;
    }
}
