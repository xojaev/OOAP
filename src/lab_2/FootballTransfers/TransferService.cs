namespace FootballTransfers;

public class TransferService
{
    private readonly TransferRepository repository;
    private readonly DemoData data;

    public TransferService(TransferRepository repository, DemoData data)
    {
        this.repository = repository;
        this.data = data;
    }

    public TransferStatus ProcessTransfer(TransferRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var representative = data.FindRepresentative(request.RepresentativeId)
            ?? throw new KeyNotFoundException("Representative not found.");
        var player = data.FindPlayer(request.PlayerId)
            ?? throw new KeyNotFoundException("Player not found.");
        var sellingClub = player.CurrentClub;
        var buyingClub = representative.Club;
        var transfer = new Transfer(player, sellingClub, buyingClub, request.Price, request.Date, data.Window);

        bool valid = data.Window.IsOpen(request.Date)
            && (sellingClub is null || sellingClub.Id != buyingClub.Id)
            && player.HasAcceptedTerms
            && (sellingClub is null || player.CurrentContract is null ||
                player.CurrentContract.CheckValidity(request.Date))
            && (sellingClub is null || sellingClub.ConfirmRelease(transfer))
            && buyingClub.ConfirmOffer(transfer);

        if (!valid)
        {
            transfer.SetStatus(TransferStatus.Rejected);
            return transfer.Status;
        }

        transfer.SetStatus(data.Regulator.Register(transfer));
        if (transfer.Status == TransferStatus.Registered && !repository.Save(transfer))
            throw new InvalidOperationException("Registered transfer was not saved.");

        return transfer.Status;
    }
}
