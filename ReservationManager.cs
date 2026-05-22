using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;

namespace City_Courts
{
    internal class ReservationManager
    {
        private readonly DatabaseManager databaseManager = new DatabaseManager();
        public void EnsureReservationHistoryColumns()
        {
            EnsureReservationColumn("CreatedAt", "DATETIME");
            EnsureReservationColumn("PaymentMode", "TEXT(50)");
            EnsureReservationColumn("AmountDue", "CURRENCY");
            EnsureReservationColumn("PaymentStatus", "TEXT(50)");
            EnsureReservationColumn("Rating", "INTEGER");
            EnsureReservationColumn("FeedbackComment", "MEMO");
            EnsureReservationColumn("CancelledBy", "TEXT(100)");
        }

        private void EnsureReservationColumn(string columnName, string dataType)
        {
            if (!databaseManager.ColumnExists("tblReservations", columnName))
            {
                databaseManager.ExecuteNonQuery($"ALTER TABLE tblReservations ADD COLUMN {columnName} {dataType}");
            }
        }

        public List<CourtOption> GetAvailableCourts()
        {
            const string query = "SELECT CourtID, CourtName FROM tblCourts WHERE Status = 'Available' ORDER BY CourtName";
            DataTable dataTable = databaseManager.ExecuteQuery(query);
            List<CourtOption> courts = new List<CourtOption>();

            foreach (DataRow row in dataTable.Rows)
            {
                courts.Add(new CourtOption
                {
                    CourtID = Convert.ToInt32(row["CourtID"]),
                    CourtName = row["CourtName"].ToString() ?? string.Empty
                });
            }

            return courts;
        }

        public bool HasConflict(int courtId, DateTime reservationDate, DateTime startTime, DateTime endTime)
        {
            const string query = @"SELECT StartTime, EndTime
                                   FROM tblReservations
                                   WHERE CourtID = ?
                                   AND ReservationDate = ?
                                   AND Status = 'Approved'";

            DataTable dataTable = databaseManager.ExecuteQuery(
                query,
                new OleDbParameter("?", courtId),
                new OleDbParameter("?", reservationDate.Date));

            foreach (DataRow row in dataTable.Rows)
            {
                DateTime existingStart = Convert.ToDateTime(row["StartTime"]);
                DateTime existingEnd = Convert.ToDateTime(row["EndTime"]);

                if (startTime.TimeOfDay < existingEnd.TimeOfDay && endTime.TimeOfDay > existingStart.TimeOfDay)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CreateReservation(string reservistName, DateTime reservationDate, DateTime startTime, DateTime endTime, int courtId, int? userId, string paymentMode, decimal amountDue)
        {
            string paymentStatus = paymentMode.Equals("Cashless", StringComparison.OrdinalIgnoreCase)
                ? "Successful"
                : "Pending";

            const string query = @"INSERT INTO tblReservations
                                   (ReservistName, ReservationDate, StartTime, EndTime, Status, CourtID, UserID, CreatedAt, PaymentMode, AmountDue, PaymentStatus)
                                   VALUES (?, ?, ?, ?, 'Approved', ?, ?, ?, ?, ?, ?)";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.VarWChar) { Value = reservistName },
                new OleDbParameter("?", OleDbType.Date) { Value = reservationDate.Date },
                new OleDbParameter("?", OleDbType.Date) { Value = startTime },
                new OleDbParameter("?", OleDbType.Date) { Value = endTime },
                new OleDbParameter("?", OleDbType.Integer) { Value = courtId },
                new OleDbParameter("?", OleDbType.Integer) { Value = (object?)userId ?? DBNull.Value },
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = paymentMode },
                new OleDbParameter("?", OleDbType.Currency) { Value = amountDue },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = paymentStatus });

            return rows > 0;
        }

        public bool CreateOwnerSalesRecord(string reservistName, DateTime reservationDate, DateTime startTime, DateTime endTime, int courtId, string paymentMode, string paymentStatus, decimal amountDue)
        {
            const string query = @"INSERT INTO tblReservations
                                   (ReservistName, ReservationDate, StartTime, EndTime, Status, CourtID, UserID, CreatedAt, PaymentMode, AmountDue, PaymentStatus)
                                   VALUES (?, ?, ?, ?, 'Approved', ?, NULL, ?, ?, ?, ?)";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.VarWChar) { Value = reservistName },
                new OleDbParameter("?", OleDbType.Date) { Value = reservationDate.Date },
                new OleDbParameter("?", OleDbType.Date) { Value = startTime },
                new OleDbParameter("?", OleDbType.Date) { Value = endTime },
                new OleDbParameter("?", OleDbType.Integer) { Value = courtId },
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = paymentMode },
                new OleDbParameter("?", OleDbType.Currency) { Value = amountDue },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = paymentStatus });

            return rows > 0;
        }

        public DataTable GetReservationsForUser(int? userId, string username)
        {
            if (userId.HasValue)
            {
                const string query = @"SELECT r.ReservationID,
                                              r.ReservistName,
                                              r.ReservationDate,
                                              r.StartTime,
                                              r.EndTime,
                                              c.CourtName,
                                              r.Status,
                                              r.CreatedAt,
                                              r.PaymentMode,
                                              r.AmountDue,
                                              r.Rating,
                                              r.FeedbackComment,
                                              r.CancelledBy,
                                              c.HourlyRate,
                                              c.OwnerUserID
                                       FROM tblReservations AS r
                                       INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                       WHERE r.UserID = ?
                                       ORDER BY r.CreatedAt ASC, r.ReservationID ASC";

                return databaseManager.ExecuteQuery(query, new OleDbParameter("?", userId.Value));
            }

            const string fallbackQuery = @"SELECT r.ReservationID,
                                                  r.ReservistName,
                                                  r.ReservationDate,
                                                  r.StartTime,
                                                  r.EndTime,
                                                  c.CourtName,
                                                  r.Status,
                                                  r.CreatedAt,
                                                  r.PaymentMode,
                                                  r.AmountDue,
                                                  r.Rating,
                                                  r.FeedbackComment,
                                                  r.CancelledBy,
                                                  c.HourlyRate,
                                                  c.OwnerUserID
                                           FROM tblReservations AS r
                                           INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                           WHERE r.ReservistName = ?
                                           ORDER BY r.CreatedAt ASC, r.ReservationID ASC";

            return databaseManager.ExecuteQuery(fallbackQuery, new OleDbParameter("?", username));
        }

        public DataTable GetReservationsForOwner(int ownerUserId)
        {
            const string query = @"SELECT r.ReservationID,
                                          r.ReservistName,
                                          r.ReservationDate,
                                          r.StartTime,
                                          r.EndTime,
                                          c.CourtName,
                                          r.Status,
                                          r.CreatedAt,
                                          r.PaymentMode,
                                          r.AmountDue,
                                          r.Rating,
                                          r.FeedbackComment,
                                          r.CancelledBy,
                                          c.HourlyRate,
                                          c.OwnerUserID
                                   FROM tblReservations AS r
                                   INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                   WHERE c.OwnerUserID = ?
                                   ORDER BY r.CreatedAt DESC, r.ReservationID DESC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", ownerUserId));
        }

        public DataTable GetAllReservations()
        {
            const string query = @"SELECT r.ReservationID,
                                          r.ReservistName,
                                          r.ReservationDate,
                                          r.StartTime,
                                          r.EndTime,
                                          c.CourtName,
                                          r.Status,
                                          r.CreatedAt,
                                          r.PaymentMode,
                                          r.AmountDue,
                                          r.Rating,
                                          r.FeedbackComment,
                                          r.CancelledBy,
                                          c.HourlyRate,
                                          c.OwnerUserID
                                   FROM tblReservations AS r
                                   INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                   ORDER BY r.CreatedAt DESC, r.ReservationID DESC";

            return databaseManager.ExecuteQuery(query);
        }

        public DataTable GetSuccessfulReservationsForUserRange(int? userId, string username, DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT r.ReservationID,
                                    r.ReservistName,
                                    r.ReservationDate,
                                    r.StartTime,
                                    r.EndTime,
                                    r.Status,
                                    r.UserID,
                                    r.CourtID,
                                    r.PaymentMode,
                                    r.AmountDue,
                                    c.CourtName,
                                    c.OwnerUserID
                             FROM tblReservations AS r
                             INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                             WHERE r.Status = 'Approved'
                             AND r.ReservationDate >= ?
                             AND r.ReservationDate <= ?";

            var parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", startDate.Date),
                new OleDbParameter("?", endDate.Date)
            };

            if (userId.HasValue)
            {
                query += " AND r.UserID = ?";
                parameters.Add(new OleDbParameter("?", userId.Value));
            }
            else
            {
                query += " AND r.ReservistName = ?";
                parameters.Add(new OleDbParameter("?", username));
            }

            query += " ORDER BY r.ReservationDate ASC, r.StartTime ASC, r.ReservationID ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public int CountByStatus(DataTable reservations, string status)
        {
            return reservations.AsEnumerable()
                .Count(row => string.Equals(row["Status"]?.ToString(), status, StringComparison.OrdinalIgnoreCase));
        }

        public DataTable GetReservationsByStatus(string status, int? ownerUserId = null)
        {
            string query = @"SELECT r.ReservationID,
                                    r.ReservistName,
                                    r.ReservationDate,
                                    r.StartTime,
                                    r.EndTime,
                                    c.CourtName,
                                    r.Status,
                                    r.UserID,
                                    r.CourtID
                             FROM tblReservations AS r
                             INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                             WHERE r.Status = ?";

            var parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", status)
            };

            if (ownerUserId.HasValue)
            {
                query += " AND c.OwnerUserID = ?";
                parameters.Add(new OleDbParameter("?", ownerUserId.Value));
            }

            query += " ORDER BY r.ReservationID ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public bool UpdateReservationStatus(int reservationId, string status)
        {
            const string query = "UPDATE tblReservations SET Status = ? WHERE ReservationID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", status),
                new OleDbParameter("?", reservationId));

            return rows > 0;
        }

        public bool UpdatePaymentStatus(int reservationId, string paymentStatus, int ownerUserId)
        {
            if (!IsOwnerReservation(reservationId, ownerUserId))
            {
                return false;
            }

            const string query = "UPDATE tblReservations SET PaymentStatus = ? WHERE ReservationID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", paymentStatus),
                new OleDbParameter("?", reservationId));

            return rows > 0;
        }

        public bool CancelReservation(int reservationId, string cancelledBy = "Client")
        {
            const string query = "UPDATE tblReservations SET Status = 'Cancelled', CancelledBy = ? WHERE ReservationID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.VarWChar) { Value = cancelledBy },
                new OleDbParameter("?", OleDbType.Integer) { Value = reservationId });

            return rows > 0;
        }

        public bool SaveReservationFeedback(int reservationId, int rating, string comment)
        {
            const string query = "UPDATE tblReservations SET Rating = ?, FeedbackComment = ? WHERE ReservationID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", rating),
                new OleDbParameter("?", comment.Trim()),
                new OleDbParameter("?", reservationId));

            return rows > 0;
        }

        public DataTable GetCourtReviews(int courtId)
        {
            const string query = @"SELECT r.ReservationID,
                                          r.ReservistName,
                                          r.ReservationDate,
                                          r.Rating,
                                          r.FeedbackComment,
                                          c.CourtID,
                                          c.CourtName
                                   FROM tblReservations AS r
                                   INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                   WHERE r.CourtID = ?
                                   AND r.Rating Is Not Null
                                   AND r.Rating > 0
                                   ORDER BY r.ReservationDate DESC, r.ReservationID DESC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", courtId));
        }

        public DataTable GetTopRatedCourts(int limit = 8)
        {
            const string query = @"SELECT c.CourtID,
                                          c.CourtName,
                                          c.CourtType,
                                          AVG(r.Rating) AS AverageRating,
                                          COUNT(r.Rating) AS RatingCount
                                   FROM tblCourts AS c
                                   INNER JOIN tblReservations AS r ON c.CourtID = r.CourtID
                                   WHERE c.Status = 'Available'
                                   AND r.Rating Is Not Null
                                   AND r.Rating > 0
                                   GROUP BY c.CourtID, c.CourtName, c.CourtType
                                   ORDER BY AVG(r.Rating) DESC, COUNT(r.Rating) DESC, c.CourtName ASC";

            DataTable courts = databaseManager.ExecuteQuery(query);
            if (courts.Rows.Count <= limit)
            {
                return courts;
            }

            return courts.AsEnumerable().Take(limit).CopyToDataTable();
        }

        public bool DeleteReservation(int reservationId)
        {
            const string query = "DELETE FROM tblReservations WHERE ReservationID = ?";
            int rows = databaseManager.ExecuteNonQuery(query, new OleDbParameter("?", reservationId));
            return rows > 0;
        }

        public bool DeleteOwnerReservation(int reservationId, int ownerUserId)
        {
            if (!IsOwnerReservation(reservationId, ownerUserId))
            {
                return false;
            }

            const string query = "DELETE FROM tblReservations WHERE ReservationID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", reservationId));

            return rows > 0;
        }

        private bool IsOwnerReservation(int reservationId, int ownerUserId)
        {
            const string query = @"SELECT COUNT(*) AS MatchCount
                                   FROM tblReservations AS r
                                   INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                   WHERE r.ReservationID = ?
                                   AND c.OwnerUserID = ?";

            object? result = databaseManager.ExecuteScalar(
                query,
                new OleDbParameter("?", reservationId),
                new OleDbParameter("?", ownerUserId));

            return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
        }

        public DataTable GetDashboardReservationsForRange(DateTime startDate, DateTime endDate, bool includePending)
        {
            string statusFilter = includePending
                ? "r.Status IN ('Approved', 'Pending')"
                : "r.Status = 'Approved'";

            string query = $@"SELECT r.ReservationID,
                                     r.ReservistName,
                                     r.ReservationDate,
                                     r.StartTime,
                                     r.EndTime,
                                     r.Status,
                                     c.CourtName
                              FROM tblReservations AS r
                              INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                              WHERE {statusFilter}
                              AND r.ReservationDate >= ?
                              AND r.ReservationDate <= ?
                              ORDER BY r.ReservationDate ASC, r.StartTime ASC";

            return databaseManager.ExecuteQuery(
                query,
                new OleDbParameter("?", startDate.Date),
                new OleDbParameter("?", endDate.Date));
        }

        public DataTable GetReservationsForDate(DateTime reservationDate)
        {
            const string query = @"SELECT r.ReservationID,
                                          r.ReservistName,
                                          r.ReservationDate,
                                          r.StartTime,
                                          r.EndTime,
                                          r.Status,
                                          r.UserID,
                                          c.CourtName
                                   FROM tblReservations AS r
                                   INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                                   WHERE r.ReservationDate = ?
                                   ORDER BY r.StartTime ASC, r.ReservationID ASC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", reservationDate.Date));
        }

        public DataTable GetReservationsForRange(DateTime startDate, DateTime endDate, int? ownerUserId = null)
        {
            string query = @"SELECT r.ReservationID,
                                    r.ReservistName,
                                    r.ReservationDate,
                                    r.StartTime,
                                    r.EndTime,
                                    r.Status,
                                    r.UserID,
                                    r.CourtID,
                                    c.CourtName,
                                    c.OwnerUserID,
                                    r.CancelledBy
                             FROM tblReservations AS r
                             INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID
                             WHERE r.ReservationDate >= ?
                             AND r.ReservationDate <= ?";

            var parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", startDate.Date),
                new OleDbParameter("?", endDate.Date)
            };

            if (ownerUserId.HasValue)
            {
                query += " AND c.OwnerUserID = ?";
                parameters.Add(new OleDbParameter("?", ownerUserId.Value));
            }

            query += " ORDER BY r.ReservationDate ASC, r.StartTime ASC, r.ReservationID ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }
    }
}
