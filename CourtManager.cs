using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;

namespace City_Courts
{
    internal class CourtManager
    {
        private readonly DatabaseManager databaseManager = new DatabaseManager();

        public void EnsureCourtOwnerColumn()
        {
            if (!databaseManager.ColumnExists("tblCourts", "OwnerUserID"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN OwnerUserID INTEGER");
            }

            if (!databaseManager.ColumnExists("tblCourts", "OpeningHour"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN OpeningHour DATETIME");
            }

            if (!databaseManager.ColumnExists("tblCourts", "ClosingHour"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN ClosingHour DATETIME");
            }

            if (!databaseManager.ColumnExists("tblCourts", "HourlyRate"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN HourlyRate CURRENCY");
            }

            if (!databaseManager.ColumnExists("tblCourts", "Accessibility"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN Accessibility TEXT(20)");
            }

            if (!databaseManager.ColumnExists("tblCourts", "Inclusions"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN Inclusions LONGTEXT");
            }

            if (!databaseManager.ColumnExists("tblCourts", "CityID"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN CityID INTEGER");
            }

            if (!databaseManager.ColumnExists("tblCourts", "BarangayID"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN BarangayID INTEGER");
            }

            if (!databaseManager.ColumnExists("tblCourts", "StreetAddress"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN StreetAddress TEXT(255)");
            }

            if (!databaseManager.ColumnExists("tblCourts", "QrCodePath"))
            {
                databaseManager.ExecuteNonQuery("ALTER TABLE tblCourts ADD COLUMN QrCodePath LONGTEXT");
            }
        }

        public DataTable GetAllCourts()
        {
            const string query = @"SELECT CourtID, CourtName, CourtType, Status, OwnerUserID,
                                          OpeningHour, ClosingHour, HourlyRate, Accessibility, Inclusions,
                                          CityID, BarangayID, StreetAddress, QrCodePath
                                   FROM tblCourts
                                   ORDER BY CourtName ASC";

            return databaseManager.ExecuteQuery(query);
        }

        public DataTable GetCities()
        {
            const string query = "SELECT ID, CityName FROM tblCities ORDER BY CityName ASC";
            return databaseManager.ExecuteQuery(query);
        }

        public DataTable GetBarangaysForCity(int cityId)
        {
            const string query = "SELECT ID, BarangayName, CityID FROM tblBarangays WHERE CityID = ? ORDER BY BarangayName ASC";
            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", cityId));
        }

        public DataTable GetAvailableCourtDetails()
        {
            const string query = @"SELECT c.CourtID, c.CourtName, c.CourtType, c.Status, c.OwnerUserID,
                                          c.OpeningHour, c.ClosingHour, c.HourlyRate, c.Accessibility,
                                          c.Inclusions, c.CityID, c.BarangayID, c.StreetAddress, c.QrCodePath,
                                          ci.CityName, b.BarangayName, u.PhoneNumber
                                   FROM ((tblCourts AS c
                                   LEFT JOIN tblCities AS ci ON c.CityID = ci.ID)
                                   LEFT JOIN tblBarangays AS b ON c.BarangayID = b.ID)
                                   LEFT JOIN tblUsers AS u ON c.OwnerUserID = u.UserID
                                   WHERE c.Status = 'Available'
                                   ORDER BY c.CourtName ASC";

            return databaseManager.ExecuteQuery(query);
        }

        public DataTable GetAvailableCourtDetails(int? cityId, int? barangayId, string? courtType)
        {
            string query = @"SELECT c.CourtID, c.CourtName, c.CourtType, c.Status, c.OwnerUserID,
                                    c.OpeningHour, c.ClosingHour, c.HourlyRate, c.Accessibility,
                                    c.Inclusions, c.CityID, c.BarangayID, c.StreetAddress, c.QrCodePath,
                                    ci.CityName, b.BarangayName, u.PhoneNumber
                             FROM ((tblCourts AS c
                             LEFT JOIN tblCities AS ci ON c.CityID = ci.ID)
                             LEFT JOIN tblBarangays AS b ON c.BarangayID = b.ID)
                             LEFT JOIN tblUsers AS u ON c.OwnerUserID = u.UserID
                             WHERE c.Status = 'Available'";

            var parameters = new List<OleDbParameter>();

            if (cityId.HasValue)
            {
                query += " AND c.CityID = ?";
                parameters.Add(new OleDbParameter("?", cityId.Value));
            }

            if (barangayId.HasValue)
            {
                query += " AND c.BarangayID = ?";
                parameters.Add(new OleDbParameter("?", barangayId.Value));
            }

            if (!string.IsNullOrWhiteSpace(courtType))
            {
                query += " AND c.CourtType = ?";
                parameters.Add(new OleDbParameter("?", courtType.Trim()));
            }

            query += " ORDER BY c.CourtName ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public DataTable GetAvailableCourtTypes()
        {
            const string query = @"SELECT DISTINCT CourtType
                                   FROM tblCourts
                                   WHERE Status = 'Available'
                                   AND CourtType IS NOT NULL
                                   AND CourtType <> ''
                                   ORDER BY CourtType ASC";

            return databaseManager.ExecuteQuery(query);
        }

        public DataTable GetCourtDetails(int courtId)
        {
            const string query = @"SELECT c.CourtID, c.CourtName, c.CourtType, c.Status, c.OwnerUserID,
                                          c.OpeningHour, c.ClosingHour, c.HourlyRate, c.Accessibility,
                                          c.Inclusions, c.CityID, c.BarangayID, c.StreetAddress, c.QrCodePath,
                                          ci.CityName, b.BarangayName, u.PhoneNumber
                                   FROM ((tblCourts AS c
                                   LEFT JOIN tblCities AS ci ON c.CityID = ci.ID)
                                   LEFT JOIN tblBarangays AS b ON c.BarangayID = b.ID)
                                   LEFT JOIN tblUsers AS u ON c.OwnerUserID = u.UserID
                                   WHERE c.CourtID = ?";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", courtId));
        }

        public DataTable SearchCourts(string searchText, string statusFilter, int? ownerUserId = null)
        {
            string query = @"SELECT CourtID, CourtName, CourtType, Status, OwnerUserID,
                                    OpeningHour, ClosingHour, HourlyRate, Accessibility, Inclusions,
                                    CityID, BarangayID, StreetAddress, QrCodePath
                             FROM tblCourts
                             WHERE 1 = 1";

            var parameters = new System.Collections.Generic.List<OleDbParameter>();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query += " AND (CourtName LIKE ? OR CourtType LIKE ?)";
                string pattern = $"%{searchText.Trim()}%";
                parameters.Add(new OleDbParameter("?", pattern));
                parameters.Add(new OleDbParameter("?", pattern));
            }

            if (!string.Equals(statusFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                query += " AND Status = ?";
                parameters.Add(new OleDbParameter("?", statusFilter));
            }

            if (ownerUserId.HasValue)
            {
                query += " AND OwnerUserID = ?";
                parameters.Add(new OleDbParameter("?", ownerUserId.Value));
            }

            query += " ORDER BY CourtName ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public List<CourtOption> GetCourtsForOwner(int ownerUserId, bool availableOnly = false)
        {
            string query = availableOnly
                ? "SELECT CourtID, CourtName FROM tblCourts WHERE OwnerUserID = ? AND Status = 'Available' ORDER BY CourtName"
                : "SELECT CourtID, CourtName FROM tblCourts WHERE OwnerUserID = ? ORDER BY CourtName";

            DataTable dataTable = databaseManager.ExecuteQuery(query, new OleDbParameter("?", ownerUserId));
            List<CourtOption> courts = new List<CourtOption>();

            foreach (DataRow row in dataTable.Rows)
            {
                courts.Add(new CourtOption
                {
                    CourtID = Convert.ToInt32(row["CourtID"]),
                    CourtName = row["CourtName"]?.ToString() ?? string.Empty
                });
            }

            return courts;
        }

        public bool CourtNameExists(string courtName, int? excludeCourtId = null)
        {
            string query = "SELECT COUNT(*) AS CourtCount FROM tblCourts WHERE CourtName = ?";
            var parameters = new System.Collections.Generic.List<OleDbParameter>
            {
                new OleDbParameter("?", courtName.Trim())
            };

            if (excludeCourtId.HasValue)
            {
                query += " AND CourtID <> ?";
                parameters.Add(new OleDbParameter("?", excludeCourtId.Value));
            }

            DataTable dataTable = databaseManager.ExecuteQuery(query, parameters.ToArray());
            int count = Convert.ToInt32(dataTable.Rows[0]["CourtCount"]);
            return count > 0;
        }

        public bool CreateCourt(string courtName, string courtType, string status, int? ownerUserId = null)
        {
            const string query = "INSERT INTO tblCourts (CourtName, CourtType, Status, OwnerUserID) VALUES (?, ?, ?, ?)";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", courtName.Trim()),
                new OleDbParameter("?", courtType.Trim()),
                new OleDbParameter("?", status.Trim()),
                new OleDbParameter("?", (object?)ownerUserId ?? DBNull.Value));

            return rows > 0;
        }

        public bool CreateCourt(
            string courtName,
            string courtType,
            string status,
            int? ownerUserId,
            DateTime openingHour,
            DateTime closingHour,
            decimal hourlyRate,
            string accessibility,
            string inclusions,
            int cityId,
            int barangayId,
            string streetAddress)
        {
            const string query = @"INSERT INTO tblCourts
                                   (CourtName, CourtType, Status, OwnerUserID, OpeningHour, ClosingHour, HourlyRate,
                                    Accessibility, Inclusions, CityID, BarangayID, StreetAddress)
                                   VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", courtName.Trim()),
                new OleDbParameter("?", courtType.Trim()),
                new OleDbParameter("?", status.Trim()),
                new OleDbParameter("?", (object?)ownerUserId ?? DBNull.Value),
                new OleDbParameter("?", openingHour),
                new OleDbParameter("?", closingHour),
                new OleDbParameter("?", hourlyRate),
                new OleDbParameter("?", accessibility.Trim()),
                new OleDbParameter("?", inclusions.Trim()),
                new OleDbParameter("?", cityId),
                new OleDbParameter("?", barangayId),
                new OleDbParameter("?", streetAddress.Trim()));

            return rows > 0;
        }

        public bool UpdateCourt(int courtId, string courtName, string courtType, string status)
        {
            const string query = "UPDATE tblCourts SET CourtName = ?, CourtType = ?, Status = ? WHERE CourtID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", courtName.Trim()),
                new OleDbParameter("?", courtType.Trim()),
                new OleDbParameter("?", status.Trim()),
                new OleDbParameter("?", courtId));

            return rows > 0;
        }

        public bool UpdateCourt(
            int courtId,
            string courtName,
            string courtType,
            string status,
            DateTime openingHour,
            DateTime closingHour,
            decimal hourlyRate,
            string accessibility,
            string inclusions,
            int cityId,
            int barangayId,
            string streetAddress)
        {
            const string query = @"UPDATE tblCourts
                                   SET CourtName = ?,
                                       CourtType = ?,
                                       Status = ?,
                                       OpeningHour = ?,
                                       ClosingHour = ?,
                                       HourlyRate = ?,
                                       Accessibility = ?,
                                       Inclusions = ?,
                                       CityID = ?,
                                       BarangayID = ?,
                                       StreetAddress = ?
                                   WHERE CourtID = ?";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", courtName.Trim()),
                new OleDbParameter("?", courtType.Trim()),
                new OleDbParameter("?", status.Trim()),
                new OleDbParameter("?", openingHour),
                new OleDbParameter("?", closingHour),
                new OleDbParameter("?", hourlyRate),
                new OleDbParameter("?", accessibility.Trim()),
                new OleDbParameter("?", inclusions.Trim()),
                new OleDbParameter("?", cityId),
                new OleDbParameter("?", barangayId),
                new OleDbParameter("?", streetAddress.Trim()),
                new OleDbParameter("?", courtId));

            return rows > 0;
        }

        public bool HasReservations(int courtId)
        {
            const string query = "SELECT COUNT(*) AS ReservationCount FROM tblReservations WHERE CourtID = ?";
            DataTable dataTable = databaseManager.ExecuteQuery(query, new OleDbParameter("?", courtId));
            int count = Convert.ToInt32(dataTable.Rows[0]["ReservationCount"]);
            return count > 0;
        }

        public bool DeleteCourt(int courtId)
        {
            const string query = "DELETE FROM tblCourts WHERE CourtID = ?";
            int rows = databaseManager.ExecuteNonQuery(query, new OleDbParameter("?", courtId));
            return rows > 0;
        }

        public bool UpdateCourtQrCode(int courtId, string? qrCodePath)
        {
            const string query = "UPDATE tblCourts SET QrCodePath = ? WHERE CourtID = ?";
            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.LongVarWChar) { Value = string.IsNullOrWhiteSpace(qrCodePath) ? DBNull.Value : qrCodePath.Trim() },
                new OleDbParameter("?", OleDbType.Integer) { Value = courtId });

            return rows > 0;
        }

        public bool DeleteCourtAndRelatedRecords(int courtId)
        {
            foreach (int eventId in GetEventIdsForCourt(courtId))
            {
                if (databaseManager.TableExists("tblEventParticipants"))
                {
                    databaseManager.ExecuteNonQuery(
                        "DELETE FROM tblEventParticipants WHERE EventID = ?",
                        new OleDbParameter("?", eventId));
                }

                if (databaseManager.TableExists("tblEventPhotos"))
                {
                    databaseManager.ExecuteNonQuery(
                        "DELETE FROM tblEventPhotos WHERE EventID = ?",
                        new OleDbParameter("?", eventId));
                }
            }

            if (databaseManager.TableExists("tblEvents"))
            {
                databaseManager.ExecuteNonQuery(
                    "DELETE FROM tblEvents WHERE CourtID = ?",
                    new OleDbParameter("?", courtId));
            }

            if (databaseManager.TableExists("tblReservations"))
            {
                databaseManager.ExecuteNonQuery(
                    "DELETE FROM tblReservations WHERE CourtID = ?",
                    new OleDbParameter("?", courtId));
            }

            if (databaseManager.TableExists("tblCourtPhotos"))
            {
                databaseManager.ExecuteNonQuery(
                    "DELETE FROM tblCourtPhotos WHERE CourtID = ?",
                    new OleDbParameter("?", courtId));
            }

            return DeleteCourt(courtId);
        }

        private List<int> GetEventIdsForCourt(int courtId)
        {
            if (!databaseManager.TableExists("tblEvents"))
            {
                return new List<int>();
            }

            DataTable events = databaseManager.ExecuteQuery(
                "SELECT EventID FROM tblEvents WHERE CourtID = ?",
                new OleDbParameter("?", courtId));

            return events.AsEnumerable()
                .Select(row => Convert.ToInt32(row["EventID"]))
                .ToList();
        }

        public int CountByStatus(DataTable courts, string status)
        {
            return courts.AsEnumerable()
                .Count(row => string.Equals(row["Status"]?.ToString(), status, StringComparison.OrdinalIgnoreCase));
        }
    }
}
