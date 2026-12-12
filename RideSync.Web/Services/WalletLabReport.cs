namespace RideSync.Web.Services;

/// <summary>
/// Race Lab result for the wallet experiment. Single responsibility: carry the numbers
/// (attempts vs succeeded vs final balance) from LabService to the Lab view.
/// </summary>
public record WalletLabReport(long StartCents, int Attempts, long AmountEach, int Succeeded, long FinalCents, long ExpectedMaxSuccess)
{
    public bool Overdrawn => FinalCents < 0 || Succeeded > ExpectedMaxSuccess;
}
