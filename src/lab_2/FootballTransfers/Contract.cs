namespace FootballTransfers;

public class Contract
{
    private readonly string status;
    public string Status => status;
    private readonly DateTime contractUntil;
    public DateTime ContractUntil => contractUntil;

    public Contract(string status, DateTime contractUntil)
    {
        if (string.IsNullOrWhiteSpace(status)) throw new ArgumentException("Status is required.", nameof(status));

        this.status = status;
        this.contractUntil = contractUntil;
    }

    public bool CheckValidity(DateTime date) =>
        string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase)
        && date <= ContractUntil;
}
