namespace NeGerekApi.Models
{
    public class Enums
    {

        public enum UserStatus { Active, Suspended, Deleted }
        public enum ListingType { Sale, DonateEligible }
        public enum ListingStatus { Active, Locked, Completed, Cancelled }
        public enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }
        public enum DonationRequestStatus { Pending, Approved, Rejected, Cancelled }
        public enum DonationStatus { Approved, Delivered, Cancelled }
        public enum ComboVisibility { Private, Friends, Public }
        public enum ComboStatus { Draft, Published, Archived }
        public enum AppLanguage { en, tr, de }
        public enum FontSize { small, medium, large }
        public enum TransactionDirection { Income, Expense }
    }
}
