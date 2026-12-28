namespace ChangeOil.Model.Enums
{
    /// <summary>
    /// The tabs of the repairs screen. InProgress and WaitingForParts can switch back and forth;
    /// InProgress -> Finished is final and needs the labour price.
    /// </summary>
    public enum RepairStatus
    {
        InProgress = 0,
        WaitingForParts = 1,
        Finished = 2
    }
}
