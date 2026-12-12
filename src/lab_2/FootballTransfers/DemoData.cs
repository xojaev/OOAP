namespace FootballTransfers;

// Заранее зарегистрированные данные для демонстрации без базы пользователей.
public class DemoData
{
    private readonly Dictionary<Guid, ClubRepresentative> representatives = new();
    private readonly Dictionary<Guid, Player> players = new();

    public TransferWindow Window { get; }
    public Regulator Regulator { get; }

    public DemoData()
    {
        var buyingClub = new Club("North FC", "England");
        var sellingClub = new Club("South FC", "England");
        var representativeId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var playerId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var freeAgentId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        representatives.Add(representativeId, new ClubRepresentative(representativeId, "Alex", buyingClub));

        var player = new Player(playerId, "Sam", sellingClub,
            new Contract("Active", new DateTime(2030, 12, 31)), 25_000_000m, false);
        player.AcceptTerms(buyingClub, 20_000_000m);
        players.Add(playerId, player);

        var freeAgent = new Player(freeAgentId, "Chris", null, null, 2_000_000m, false);
        freeAgent.AcceptTerms(buyingClub, 0m);
        players.Add(freeAgentId, freeAgent);

        Window = new TransferWindow(new DateTime(2026, 1, 1), new DateTime(2030, 12, 31));
        Regulator = new Regulator("League");
    }

    public ClubRepresentative? FindRepresentative(Guid id) => representatives.GetValueOrDefault(id);
    public Player? FindPlayer(Guid id) => players.GetValueOrDefault(id);
}
