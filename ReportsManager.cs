using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace City_Courts
{
    internal class ReportsManager
    {
        private readonly DatabaseManager databaseManager = new DatabaseManager();

        public DataTable GetReservationAnalyticsData(int? ownerUserId = null)
        {
            string query = @"SELECT r.ReservationID,
                                    r.ReservistName,
                                    r.ReservationDate,
                                    r.StartTime,
                                    r.EndTime,
                                    r.Status,
                                    r.CreatedAt,
                                    r.PaymentMode,
                                    r.PaymentStatus,
                                    c.CourtName,
                                    c.CourtType
                             FROM tblReservations AS r
                             INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID";

            if (ownerUserId.HasValue)
            {
                query += " WHERE c.OwnerUserID = ?";
            }

            query += " ORDER BY r.ReservationDate ASC, r.ReservationID ASC";

            return ownerUserId.HasValue
                ? databaseManager.ExecuteQuery(query, new System.Data.OleDb.OleDbParameter("?", ownerUserId.Value))
                : databaseManager.ExecuteQuery(query);
        }

        public DataTable GetSalesReportData(int ownerUserId)
        {
            string query = BuildSalesReportQuery("WHERE c.OwnerUserID = ?");
            DataTable source = databaseManager.ExecuteQuery(query, new OleDbParameter("?", ownerUserId));
            DataTable report = BuildSalesReportTable(source);
            AppendEventSalesRows(report, GetEventSalesSource("WHERE e.OwnerUserID = ?", new OleDbParameter("?", ownerUserId)));
            return report;
        }

        public DataTable GetAllSalesReportData()
        {
            DataTable source = databaseManager.ExecuteQuery(BuildSalesReportQuery(string.Empty));
            DataTable report = BuildSalesReportTable(source);
            AppendEventSalesRows(report, GetEventSalesSource(string.Empty));
            return report;
        }

        public DataTable GetEventSalesReportData(int ownerUserId, int? eventId = null)
        {
            string whereClause = "WHERE e.OwnerUserID = ?";
            List<OleDbParameter> parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", ownerUserId)
            };

            if (eventId.HasValue)
            {
                whereClause += " AND e.EventID = ?";
                parameters.Add(new OleDbParameter("?", eventId.Value));
            }

            DataTable report = CreateSalesReportTable();
            AppendEventSalesRows(report, GetEventSalesSource(whereClause, parameters.ToArray()));
            return report;
        }

        public DataTable GetSalesEventOptions(int ownerUserId)
        {
            if (!databaseManager.TableExists("tblEvents"))
            {
                return new DataTable();
            }

            const string query = @"SELECT e.EventID,
                                          e.EventName,
                                          e.EventDate,
                                          c.CourtName
                                   FROM tblEvents AS e
                                   INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                                   WHERE e.OwnerUserID = ?
                                   ORDER BY e.EventDate DESC, e.EventName ASC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", ownerUserId));
        }

        private static string BuildSalesReportQuery(string whereClause)
        {
            string query = @"SELECT r.ReservationID,
                                    r.ReservationDate,
                                    c.CourtName,
                                    r.ReservistName,
                                    r.StartTime,
                                    r.EndTime,
                                    r.AmountDue,
                                    c.HourlyRate,
                                    r.PaymentMode,
                                    r.PaymentStatus,
                                    r.Status
                             FROM tblReservations AS r
                             INNER JOIN tblCourts AS c ON r.CourtID = c.CourtID";

            if (!string.IsNullOrWhiteSpace(whereClause))
            {
                query += " " + whereClause;
            }

            query += " ORDER BY r.ReservationDate DESC, r.StartTime DESC, r.ReservationID DESC";
            return query;
        }

        private static DataTable BuildSalesReportTable(DataTable source)
        {
            DataTable report = CreateSalesReportTable();

            foreach (DataRow row in source.Rows)
            {
                AddReservationSalesRow(report, row);
            }

            return report;
        }

        private static DataTable CreateSalesReportTable()
        {
            DataTable report = new DataTable();
            report.Columns.Add("RecordType", typeof(string));
            report.Columns.Add("RecordID", typeof(string));
            report.Columns.Add("ReservationID", typeof(int));
            report.Columns.Add("EventID", typeof(int));
            report.Columns.Add("ParticipantID", typeof(int));
            report.Columns.Add("EventName", typeof(string));
            report.Columns.Add("BookingDate", typeof(string));
            report.Columns.Add("CourtName", typeof(string));
            report.Columns.Add("ReservistName", typeof(string));
            report.Columns.Add("StartTime", typeof(string));
            report.Columns.Add("EndTime", typeof(string));
            report.Columns.Add("AmountDue", typeof(decimal));
            report.Columns.Add("PaymentMode", typeof(string));
            report.Columns.Add("PaymentStatus", typeof(string));
            report.Columns.Add("ReservationStatus", typeof(string));
            report.Columns.Add("ReservationDateValue", typeof(DateTime));
            report.Columns.Add("StartHour", typeof(int));
            return report;
        }

        private static void AddReservationSalesRow(DataTable report, DataRow row)
        {
            int reservationId = Convert.ToInt32(row["ReservationID"]);
            string paymentMode = row["PaymentMode"]?.ToString() ?? string.Empty;
            string storedPaymentStatus = row.Table.Columns.Contains("PaymentStatus")
                ? row["PaymentStatus"]?.ToString() ?? string.Empty
                : string.Empty;

            report.Rows.Add(
                "Reservation",
                $"R-{reservationId}",
                reservationId,
                DBNull.Value,
                DBNull.Value,
                DBNull.Value,
                Convert.ToDateTime(row["ReservationDate"]).ToString("MMM d, yyyy"),
                row["CourtName"]?.ToString() ?? string.Empty,
                row["ReservistName"]?.ToString() ?? string.Empty,
                Convert.ToDateTime(row["StartTime"]).ToString("h:mm tt"),
                Convert.ToDateTime(row["EndTime"]).ToString("h:mm tt"),
                GetAmountDue(row),
                paymentMode,
                ResolvePaymentStatus(paymentMode, storedPaymentStatus),
                row["Status"]?.ToString() ?? string.Empty,
                Convert.ToDateTime(row["ReservationDate"]).Date,
                Convert.ToDateTime(row["StartTime"]).Hour);
        }

        private DataTable GetEventSalesSource(string whereClause, params OleDbParameter[] parameters)
        {
            if (!databaseManager.TableExists("tblEvents") || !databaseManager.TableExists("tblEventParticipants"))
            {
                return new DataTable();
            }

            string query = @"SELECT p.ParticipantID,
                                    p.EventID,
                                    p.ParticipantName,
                                    p.CreatedAt,
                                    p.PaymentMode,
                                    p.AmountPaid,
                                    p.Status AS RegistrationStatus,
                                    e.EventName,
                                    e.EventDate,
                                    e.EndDate,
                                    e.StartTime,
                                    e.EndTime,
                                    e.Status AS EventStatus,
                                    c.CourtName
                             FROM (tblEventParticipants AS p
                             INNER JOIN tblEvents AS e ON p.EventID = e.EventID)
                             INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID";

            if (!string.IsNullOrWhiteSpace(whereClause))
            {
                query += " " + whereClause;
            }

            query += " ORDER BY e.EventDate DESC, e.StartTime DESC, p.ParticipantID DESC";
            return databaseManager.ExecuteQuery(query, parameters);
        }

        private static void AppendEventSalesRows(DataTable report, DataTable source)
        {
            foreach (DataRow row in source.Rows)
            {
                int eventId = Convert.ToInt32(row["EventID"]);
                int participantId = Convert.ToInt32(row["ParticipantID"]);
                string eventStatus = row["EventStatus"]?.ToString() ?? string.Empty;
                string registrationStatus = row["RegistrationStatus"]?.ToString() ?? string.Empty;

                report.Rows.Add(
                    "Event",
                    $"E-{eventId}-{participantId}",
                    DBNull.Value,
                    eventId,
                    participantId,
                    row["EventName"]?.ToString() ?? string.Empty,
                    Convert.ToDateTime(row["EventDate"]).ToString("MMM d, yyyy"),
                    row["CourtName"]?.ToString() ?? string.Empty,
                    row["ParticipantName"]?.ToString() ?? string.Empty,
                    Convert.ToDateTime(row["StartTime"]).ToString("h:mm tt"),
                    Convert.ToDateTime(row["EndTime"]).ToString("h:mm tt"),
                    row["AmountPaid"] == DBNull.Value ? 0m : Convert.ToDecimal(row["AmountPaid"]),
                    row["PaymentMode"]?.ToString() ?? string.Empty,
                    ResolveEventPaymentStatus(eventStatus, registrationStatus),
                    string.IsNullOrWhiteSpace(registrationStatus) ? eventStatus : registrationStatus,
                    Convert.ToDateTime(row["EventDate"]).Date,
                    Convert.ToDateTime(row["StartTime"]).Hour);
            }
        }

        private static string ResolveEventPaymentStatus(string eventStatus, string registrationStatus)
        {
            if (eventStatus.Equals("Canceled", StringComparison.OrdinalIgnoreCase) ||
                registrationStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return "Unsuccessful";
            }

            return "Successful";
        }

        private static decimal GetAmountDue(DataRow row)
        {
            decimal storedAmount = row.Table.Columns.Contains("AmountDue") && row["AmountDue"] != DBNull.Value
                ? Convert.ToDecimal(row["AmountDue"])
                : 0m;
            if (storedAmount > 0m)
            {
                return storedAmount;
            }

            if (!row.Table.Columns.Contains("HourlyRate") || row["HourlyRate"] == DBNull.Value)
            {
                return storedAmount;
            }

            DateTime startTime = Convert.ToDateTime(row["StartTime"]);
            DateTime endTime = Convert.ToDateTime(row["EndTime"]);
            decimal hours = Convert.ToDecimal(Math.Max(0d, (endTime - startTime).TotalHours));
            decimal hourlyRate = Convert.ToDecimal(row["HourlyRate"]);
            return hourlyRate * hours;
        }

        private static string ResolvePaymentStatus(string paymentMode, string storedPaymentStatus)
        {
            if (!string.IsNullOrWhiteSpace(storedPaymentStatus))
            {
                return storedPaymentStatus;
            }

            return paymentMode.Equals("Cashless", StringComparison.OrdinalIgnoreCase)
                ? "Successful"
                : "Pending";
        }
    }
}
