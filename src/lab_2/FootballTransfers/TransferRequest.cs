namespace FootballTransfers;

public class TransferRequest
{
    public Guid RepresentativeId { get; set; }
    public Guid PlayerId { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}
