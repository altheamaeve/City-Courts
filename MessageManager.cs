using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;

namespace City_Courts
{
    internal class MessageManager
    {
        private readonly DatabaseManager databaseManager = new DatabaseManager();

        public void EnsureMessagesTable()
        {
            try
            {
                databaseManager.ExecuteScalar("SELECT COUNT(*) FROM tblMessages");
                EnsureMessageColumns();
                BackfillDirectMessageColumns();
                ReassignRefundRequestsToCourtOwners();
                return;
            }
            catch
            {
            }

            const string createTableQuery = @"CREATE TABLE tblMessages
                                              (
                                                  MessageID AUTOINCREMENT PRIMARY KEY,
                                                  UserID INTEGER NOT NULL,
                                                  SenderRole TEXT(20) NOT NULL,
                                                  MessageText MEMO NOT NULL,
                                                  SentAt DATETIME NOT NULL,
                                                  SenderUserID INTEGER,
                                                  ReceiverUserID INTEGER,
                                                  DeletedForSender YESNO,
                                                  DeletedForReceiver YESNO
                                              )";

            databaseManager.ExecuteNonQuery(createTableQuery);
            EnsureMessageColumns();
        }

        private void EnsureMessageColumns()
        {
            EnsureMessageColumn("SenderUserID", "INTEGER");
            EnsureMessageColumn("ReceiverUserID", "INTEGER");
            EnsureMessageColumn("DeletedForSender", "YESNO");
            EnsureMessageColumn("DeletedForReceiver", "YESNO");
        }

        private void EnsureMessageColumn(string columnName, string dataType)
        {
            if (!databaseManager.ColumnExists("tblMessages", columnName))
            {
                databaseManager.ExecuteNonQuery($"ALTER TABLE tblMessages ADD COLUMN {columnName} {dataType}");
            }
        }

        private void BackfillDirectMessageColumns()
        {
            int systemOwnerId = GetSystemOwnerUserId();
            if (systemOwnerId <= 0)
            {
                return;
            }

            databaseManager.ExecuteNonQuery(
                @"UPDATE tblMessages
                  SET SenderUserID = UserID, ReceiverUserID = ?
                  WHERE SenderUserID IS NULL AND ReceiverUserID IS NULL
                  AND (SenderRole IS NULL OR SenderRole <> 'Admin')",
                new OleDbParameter("?", systemOwnerId));

            databaseManager.ExecuteNonQuery(
                @"UPDATE tblMessages
                  SET SenderUserID = ?, ReceiverUserID = UserID
                  WHERE SenderUserID IS NULL AND ReceiverUserID IS NULL
                  AND SenderRole = 'Admin'",
                new OleDbParameter("?", systemOwnerId));
        }

        private void ReassignRefundRequestsToCourtOwners()
        {
            int systemOwnerId = GetSystemOwnerUserId();
            if (systemOwnerId <= 0)
            {
                return;
            }

            DataTable refundMessages = databaseManager.ExecuteQuery(
                @"SELECT MessageID, SenderUserID, MessageText
                  FROM tblMessages
                  WHERE ReceiverUserID = ?
                  AND MessageText LIKE ?",
                new OleDbParameter("?", systemOwnerId),
                new OleDbParameter("?", "%Refund request:%"));

            foreach (DataRow row in refundMessages.Rows)
            {
                if (row["SenderUserID"] == DBNull.Value)
                {
                    continue;
                }

                int clientUserId = Convert.ToInt32(row["SenderUserID"]);
                int? ownerUserId = FindRefundOwnerForClientMessage(clientUserId, row["MessageText"]?.ToString() ?? string.Empty);
                if (!ownerUserId.HasValue || ownerUserId.Value == systemOwnerId)
                {
                    continue;
                }

                databaseManager.ExecuteNonQuery(
                    @"UPDATE tblMessages
                      SET ReceiverUserID = ?
                      WHERE MessageID = ?",
                    new OleDbParameter("?", ownerUserId.Value),
                    new OleDbParameter("?", Convert.ToInt32(row["MessageID"])));
            }
        }

        private int? FindRefundOwnerForClientMessage(int clientUserId, string messageText)
        {
            if (messageText.Contains("event registration", StringComparison.OrdinalIgnoreCase))
            {
                object? eventOwner = databaseManager.ExecuteScalar(
                    @"SELECT TOP 1 c.OwnerUserID
                      FROM (tblEventParticipants AS p
                      INNER JOIN tblEvents AS e ON p.EventID = e.EventID)
                      INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                      WHERE p.UserID = ?
                      ORDER BY p.CancelledAt DESC, p.CreatedAt DESC, p.ParticipantID DESC",
                    new OleDbParameter("?", clientUserId));

                if (eventOwner != null && eventOwner != DBNull.Value)
                {
                    return Convert.ToInt32(eventOwner);
                }
            }

            object? reservationOwner = databaseManager.ExecuteScalar(
                @"SELECT TOP 1 c.OwnerUserID
                  FROM tblReservations AS r
                  INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                  WHERE r.UserID = ?
                  ORDER BY r.CreatedAt DESC, r.ReservationID DESC",
                new OleDbParameter("?", clientUserId));

            return reservationOwner == null || reservationOwner == DBNull.Value
                ? null
                : Convert.ToInt32(reservationOwner);
        }

        public bool SendMessage(int userId, string senderRole, string messageText)
        {
            int systemOwnerId = GetSystemOwnerUserId();
            if (systemOwnerId <= 0)
            {
                return false;
            }

            if (senderRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return SendMessage(systemOwnerId, userId, senderRole, messageText);
            }

            return SendMessage(userId, systemOwnerId, senderRole, messageText);
        }

        public bool SendMessage(int senderUserId, int receiverUserId, string senderRole, string messageText)
        {
            EnsureMessagesTable();

            const string query = @"INSERT INTO tblMessages
                                   (UserID, SenderRole, MessageText, SentAt, SenderUserID, ReceiverUserID, DeletedForSender, DeletedForReceiver)
                                   VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

            int clientThreadUserId = senderRole.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? receiverUserId
                : senderUserId;

            return databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.Integer) { Value = clientThreadUserId },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = senderRole.Trim() },
                new OleDbParameter("?", OleDbType.LongVarWChar) { Value = messageText.Trim() },
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now },
                new OleDbParameter("?", OleDbType.Integer) { Value = senderUserId },
                new OleDbParameter("?", OleDbType.Integer) { Value = receiverUserId },
                new OleDbParameter("?", OleDbType.Boolean) { Value = false },
                new OleDbParameter("?", OleDbType.Boolean) { Value = false }) > 0;
        }

        public DataTable GetConversation(int userId)
        {
            const string query = @"SELECT MessageID, UserID, SenderRole, MessageText, SentAt
                                   FROM tblMessages
                                   WHERE UserID = ?
                                   ORDER BY SentAt ASC, MessageID ASC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", userId));
        }

        public DataTable GetConversation(int currentUserId, int contactUserId)
        {
            EnsureMessagesTable();

            const string query = @"SELECT MessageID, UserID, SenderRole, MessageText, SentAt, SenderUserID, ReceiverUserID,
                                          DeletedForSender, DeletedForReceiver
                                   FROM tblMessages
                                   WHERE ((SenderUserID = ? AND ReceiverUserID = ? AND (DeletedForSender = FALSE OR DeletedForSender IS NULL))
                                      OR (SenderUserID = ? AND ReceiverUserID = ? AND (DeletedForReceiver = FALSE OR DeletedForReceiver IS NULL)))
                                   ORDER BY SentAt ASC, MessageID ASC";

            return databaseManager.ExecuteQuery(
                query,
                new OleDbParameter("?", currentUserId),
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", currentUserId));
        }

        public bool DeleteConversation(int userId)
        {
            const string query = "DELETE FROM tblMessages WHERE UserID = ?";
            return databaseManager.ExecuteNonQuery(query, new OleDbParameter("?", userId)) > 0;
        }

        public bool DeleteConversationForUser(int currentUserId, int contactUserId)
        {
            EnsureMessagesTable();

            int sentRows = databaseManager.ExecuteNonQuery(
                @"UPDATE tblMessages SET DeletedForSender = TRUE
                  WHERE SenderUserID = ? AND ReceiverUserID = ?",
                new OleDbParameter("?", currentUserId),
                new OleDbParameter("?", contactUserId));

            int receivedRows = databaseManager.ExecuteNonQuery(
                @"UPDATE tblMessages SET DeletedForReceiver = TRUE
                  WHERE SenderUserID = ? AND ReceiverUserID = ?",
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", currentUserId));

            return sentRows + receivedRows > 0;
        }

        public bool DeleteMessageForUser(int messageId, int currentUserId)
        {
            EnsureMessagesTable();

            int sentRows = databaseManager.ExecuteNonQuery(
                "UPDATE tblMessages SET DeletedForSender = TRUE WHERE MessageID = ? AND SenderUserID = ?",
                new OleDbParameter("?", messageId),
                new OleDbParameter("?", currentUserId));

            int receivedRows = databaseManager.ExecuteNonQuery(
                "UPDATE tblMessages SET DeletedForReceiver = TRUE WHERE MessageID = ? AND ReceiverUserID = ?",
                new OleDbParameter("?", messageId),
                new OleDbParameter("?", currentUserId));

            return sentRows + receivedRows > 0;
        }

        public List<MessageConversationSummary> GetConversationSummaries()
        {
            const string query = @"SELECT u.UserID,
                                          u.Username,
                                          (
                                              SELECT COUNT(*)
                                              FROM tblReservations AS r
                                              WHERE r.UserID = u.UserID AND r.Status = 'Pending'
                                          ) AS PendingReservations
                                   FROM tblUsers AS u
                                   WHERE (
                                        SELECT COUNT(*)
                                        FROM tblMessages AS mx
                                        WHERE mx.UserID = u.UserID
                                   ) > 0
                                   ORDER BY u.Username";

            DataTable dataTable = databaseManager.ExecuteQuery(query);
            List<MessageConversationSummary> summaries = new List<MessageConversationSummary>();

            foreach (DataRow row in dataTable.Rows)
            {
                int userId = Convert.ToInt32(row["UserID"]);
                string preview = GetLastMessagePreview(userId);
                if (preview.Length > 35)
                {
                    preview = preview[..35] + "...";
                }

                summaries.Add(new MessageConversationSummary
                {
                    UserID = userId,
                    Username = row["Username"]?.ToString() ?? string.Empty,
                    PendingReservations = Convert.ToInt32(row["PendingReservations"]),
                    LastMessagePreview = preview
                });
            }

            return summaries;
        }

        public List<MessageConversationSummary> GetContactSummaries(int currentUserId, bool isClient, bool isCourtAdmin, bool isSystemOwner, string searchText)
        {
            EnsureMessagesTable();
            summaryContextUserId = currentUserId;

            Dictionary<int, MessageConversationSummary> contacts = new Dictionary<int, MessageConversationSummary>();

            if (isSystemOwner)
            {
                // System owners should only see people who have a direct conversation with them.
            }
            else if (isCourtAdmin)
            {
                AddContactsFromQuery(
                    contacts,
                    @"SELECT DISTINCT u.UserID, u.Username, u.Role
                      FROM (tblReservations AS r
                      INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID)
                      INNER JOIN tblUsers AS u ON r.UserID = u.UserID
                      WHERE c.OwnerUserID = ?",
                    new OleDbParameter("?", currentUserId));

                AddContactsFromQuery(
                    contacts,
                    @"SELECT DISTINCT u.UserID, u.Username, u.Role
                      FROM (tblEventParticipants AS p
                      INNER JOIN tblEvents AS e ON p.EventID = e.EventID)
                      INNER JOIN tblUsers AS u ON p.UserID = u.UserID
                      WHERE e.OwnerUserID = ?",
                    new OleDbParameter("?", currentUserId));
            }
            else if (isClient)
            {
                AddContactsFromQuery(
                    contacts,
                    @"SELECT DISTINCT u.UserID, u.Username, u.Role
                      FROM (tblReservations AS r
                      INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID)
                      INNER JOIN tblUsers AS u ON c.OwnerUserID = u.UserID
                      WHERE r.UserID = ?",
                    new OleDbParameter("?", currentUserId));

                AddContactsFromQuery(
                    contacts,
                    @"SELECT DISTINCT u.UserID, u.Username, u.Role
                      FROM (tblEventParticipants AS p
                      INNER JOIN tblEvents AS e ON p.EventID = e.EventID)
                      INNER JOIN tblUsers AS u ON e.OwnerUserID = u.UserID
                      WHERE p.UserID = ?",
                    new OleDbParameter("?", currentUserId));
            }

            AddExistingConversationContacts(contacts, currentUserId);

            IEnumerable<MessageConversationSummary> results = contacts.Values
                .Where(contact => contact.UserID != currentUserId);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                results = results.Where(contact =>
                    contact.Username.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase) ||
                    contact.Role.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return results
                .OrderByDescending(contact => HasDirectConversation(currentUserId, contact.UserID))
                .ThenBy(contact => contact.Username)
                .ToList();
        }

        public MessageConversationSummary? GetUserSummary(int userId)
        {
            DataTable user = databaseManager.ExecuteQuery(
                "SELECT UserID, Username, Role FROM tblUsers WHERE UserID = ?",
                new OleDbParameter("?", userId));

            if (user.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = user.Rows[0];
            return new MessageConversationSummary
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Username = row["Username"]?.ToString() ?? string.Empty,
                Role = row["Role"]?.ToString() ?? string.Empty,
                PendingReservations = GetPendingReservationsForUser(Convert.ToInt32(row["UserID"])),
                LastMessagePreview = string.Empty
            };
        }

        public int GetPendingReservationsForUser(int userId)
        {
            const string query = "SELECT COUNT(*) FROM tblReservations WHERE UserID = ? AND Status = 'Pending'";
            return Convert.ToInt32(databaseManager.ExecuteScalar(query, new OleDbParameter("?", userId)) ?? 0);
        }

        private string GetLastMessagePreview(int userId)
        {
            const string query = @"SELECT TOP 1 MessageText
                                   FROM tblMessages
                                   WHERE UserID = ?
                                   ORDER BY SentAt DESC, MessageID DESC";

            object? result = databaseManager.ExecuteScalar(query, new OleDbParameter("?", userId));
            return result?.ToString() ?? string.Empty;
        }

        private string GetLastDirectMessagePreview(int currentUserId, int contactUserId)
        {
            const string query = @"SELECT TOP 1 MessageText
                                   FROM tblMessages
                                   WHERE ((SenderUserID = ? AND ReceiverUserID = ?)
                                      OR (SenderUserID = ? AND ReceiverUserID = ?))
                                   ORDER BY SentAt DESC, MessageID DESC";

            object? result = databaseManager.ExecuteScalar(
                query,
                new OleDbParameter("?", currentUserId),
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", currentUserId));

            return result?.ToString() ?? string.Empty;
        }

        private bool HasDirectConversation(int currentUserId, int contactUserId)
        {
            object? result = databaseManager.ExecuteScalar(
                @"SELECT COUNT(*)
                  FROM tblMessages
                  WHERE (SenderUserID = ? AND ReceiverUserID = ?)
                     OR (SenderUserID = ? AND ReceiverUserID = ?)",
                new OleDbParameter("?", currentUserId),
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", contactUserId),
                new OleDbParameter("?", currentUserId));

            return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
        }

        private void AddExistingConversationContacts(Dictionary<int, MessageConversationSummary> contacts, int currentUserId)
        {
            AddContactsFromQuery(
                contacts,
                @"SELECT DISTINCT u.UserID, u.Username, u.Role
                  FROM tblMessages AS m
                  INNER JOIN tblUsers AS u ON m.ReceiverUserID = u.UserID
                  WHERE m.SenderUserID = ?",
                new OleDbParameter("?", currentUserId));

            AddContactsFromQuery(
                contacts,
                @"SELECT DISTINCT u.UserID, u.Username, u.Role
                  FROM tblMessages AS m
                  INNER JOIN tblUsers AS u ON m.SenderUserID = u.UserID
                  WHERE m.ReceiverUserID = ?",
                new OleDbParameter("?", currentUserId));
        }

        private void AddContactsFromQuery(Dictionary<int, MessageConversationSummary> contacts, string query, params OleDbParameter[] parameters)
        {
            DataTable table;
            try
            {
                table = databaseManager.ExecuteQuery(query, parameters);
            }
            catch
            {
                return;
            }

            foreach (DataRow row in table.Rows)
            {
                MessageConversationSummary summary = CreateSummary(row);
                contacts[summary.UserID] = summary;
            }
        }

        private MessageConversationSummary CreateSummary(DataRow row)
        {
            int userId = Convert.ToInt32(row["UserID"]);
            string preview = GetLastDirectMessagePreview(GetCurrentSummaryContextUserId(), userId);
            if (preview.Length > 35)
            {
                preview = preview[..35] + "...";
            }

            return new MessageConversationSummary
            {
                UserID = userId,
                Username = row["Username"]?.ToString() ?? string.Empty,
                Role = row["Role"]?.ToString() ?? string.Empty,
                PendingReservations = GetPendingReservationsForUser(userId),
                LastMessagePreview = preview
            };
        }

        private int summaryContextUserId;

        private int GetCurrentSummaryContextUserId()
        {
            return summaryContextUserId;
        }

        private int GetSystemOwnerUserId()
        {
            object? result = databaseManager.ExecuteScalar(
                "SELECT TOP 1 UserID FROM tblUsers WHERE Username = 'Althea' ORDER BY UserID ASC");

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            result = databaseManager.ExecuteScalar(
                "SELECT TOP 1 UserID FROM tblUsers WHERE Role = 'Admin' ORDER BY UserID ASC");

            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
    }
}
