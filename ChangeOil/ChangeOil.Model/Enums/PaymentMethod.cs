namespace ChangeOil.Model.Enums
{
    public enum PaymentMethod
    {
        /// <summary>Paid at the workshop; recorded by an employee.</summary>
        Cash = 0,

        /// <summary>Paid by the client in the mobile app (PayPal sandbox).</summary>
        PayPal = 1
    }
}
