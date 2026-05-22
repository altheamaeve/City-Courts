namespace City_Courts
{
    internal class MessageConversationSummary
    {
        public int UserID { get; set; }

        public string Username { get; set; } = string.Empty;

        public int PendingReservations { get; set; }

        public string LastMessagePreview { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string DisplayText
        {
            get
            {
                string roleText = string.IsNullOrWhiteSpace(Role) ? string.Empty : $" | {Role}";
                string pendingText = PendingReservations > 0 ? $" | Pending: {PendingReservations}" : string.Empty;
                string previewText = string.IsNullOrWhiteSpace(LastMessagePreview) ? string.Empty : $" | {LastMessagePreview}";
                return $"{Username}{roleText}{pendingText}{previewText}";
            }
        }
    }
}
