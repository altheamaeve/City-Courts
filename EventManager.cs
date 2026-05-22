using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace City_Courts
{
    internal class EventManager
    {
        private readonly DatabaseManager databaseManager = new DatabaseManager();

        public void EnsureEventsTable()
        {
            if (databaseManager.TableExists("tblEvents"))
            {
                EnsureEventColumns();
                EnsureEventParticipantsTable();
                EnsureEventPhotosTable();
                return;
            }

            const string createTableQuery = @"CREATE TABLE tblEvents
                                              (
                                                  EventID AUTOINCREMENT PRIMARY KEY,
                                                  EventName TEXT(150) NOT NULL,
                                                  EventDate DATETIME NOT NULL,
                                                  StartTime DATETIME NOT NULL,
                                                  EndTime DATETIME NOT NULL,
                                                  Description MEMO,
                                                  CourtID INTEGER NOT NULL,
                                                  OwnerUserID INTEGER NOT NULL,
                                                  CreatedAt DATETIME NOT NULL,
                                                  EndDate DATETIME,
                                                  RegistrationFee CURRENCY,
                                                  Status TEXT(40)
                                              )";

            databaseManager.ExecuteNonQuery(createTableQuery);
            EnsureEventParticipantsTable();
            EnsureEventPhotosTable();
        }

        private void EnsureEventColumns()
        {
            EnsureEventColumn("EndDate", "DATETIME");
            EnsureEventColumn("RegistrationFee", "CURRENCY");
            EnsureEventColumn("Status", "TEXT(40)");
        }

        private void EnsureEventColumn(string columnName, string dataType)
        {
            if (!databaseManager.ColumnExists("tblEvents", columnName))
            {
                databaseManager.ExecuteNonQuery($"ALTER TABLE tblEvents ADD COLUMN {columnName} {dataType}");
            }
        }

        private void EnsureEventParticipantsTable()
        {
            if (databaseManager.TableExists("tblEventParticipants"))
            {
                EnsureEventParticipantColumns();
                return;
            }

            const string createTableQuery = @"CREATE TABLE tblEventParticipants
                                              (
                                                  ParticipantID AUTOINCREMENT PRIMARY KEY,
                                                  EventID INTEGER NOT NULL,
                                                  ParticipantName TEXT(150) NOT NULL,
                                                  CreatedAt DATETIME NOT NULL,
                                                  UserID INTEGER,
                                                  PaymentMode TEXT(40),
                                                  AmountPaid CURRENCY,
                                                  Status TEXT(40),
                                                  CancelledAt DATETIME,
                                                  CancelledBy TEXT(100)
                                              )";

            databaseManager.ExecuteNonQuery(createTableQuery);
        }

        private void EnsureEventParticipantColumns()
        {
            EnsureEventParticipantColumn("UserID", "INTEGER");
            EnsureEventParticipantColumn("PaymentMode", "TEXT(40)");
            EnsureEventParticipantColumn("AmountPaid", "CURRENCY");
            EnsureEventParticipantColumn("Status", "TEXT(40)");
            EnsureEventParticipantColumn("CancelledAt", "DATETIME");
            EnsureEventParticipantColumn("CancelledBy", "TEXT(100)");
        }

        private void EnsureEventParticipantColumn(string columnName, string dataType)
        {
            if (!databaseManager.ColumnExists("tblEventParticipants", columnName))
            {
                databaseManager.ExecuteNonQuery($"ALTER TABLE tblEventParticipants ADD COLUMN {columnName} {dataType}");
            }
        }

        private void EnsureEventPhotosTable()
        {
            if (databaseManager.TableExists("tblEventPhotos"))
            {
                return;
            }

            const string createTableQuery = @"CREATE TABLE tblEventPhotos
                                              (
                                                  EventPhotoID AUTOINCREMENT PRIMARY KEY,
                                                  EventID INTEGER NOT NULL,
                                                  PhotoPath LONGTEXT NOT NULL,
                                                  UploadedAt DATETIME
                                              )";

            databaseManager.ExecuteNonQuery(createTableQuery);
        }

        public bool HasConflict(int courtId, DateTime startDate, DateTime endDate, DateTime startTime, DateTime endTime)
        {
            if (!databaseManager.TableExists("tblEvents"))
            {
                return false;
            }

            for (DateTime date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                if (HasConflictForDate(courtId, date, startTime, endTime))
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasConflict(int courtId, DateTime eventDate, DateTime startTime, DateTime endTime)
        {
            return HasConflict(courtId, eventDate, eventDate, startTime, endTime);
        }

        private bool HasConflictForDate(int courtId, DateTime eventDate, DateTime startTime, DateTime endTime)
        {
            const string reservationQuery = @"SELECT StartTime, EndTime
                                              FROM tblReservations
                                              WHERE CourtID = ?
                                              AND ReservationDate = ?
                                              AND Status = 'Approved'";

            DataTable reservations = databaseManager.ExecuteQuery(
                reservationQuery,
                new OleDbParameter("?", courtId),
                new OleDbParameter("?", eventDate.Date));

            foreach (DataRow row in reservations.Rows)
            {
                DateTime existingStart = Convert.ToDateTime(row["StartTime"]);
                DateTime existingEnd = Convert.ToDateTime(row["EndTime"]);

                if (startTime.TimeOfDay < existingEnd.TimeOfDay && endTime.TimeOfDay > existingStart.TimeOfDay)
                {
                    return true;
                }
            }

            const string eventQuery = @"SELECT StartTime, EndTime
                                        FROM tblEvents
                                        WHERE CourtID = ?
                                        AND EventDate <= ?
                                        AND (EndDate >= ? OR (EndDate IS NULL AND EventDate >= ?))
                                        AND (Status IS NULL OR Status <> 'Canceled')";

            DataTable events = databaseManager.ExecuteQuery(
                eventQuery,
                new OleDbParameter("?", courtId),
                new OleDbParameter("?", eventDate.Date),
                new OleDbParameter("?", eventDate.Date),
                new OleDbParameter("?", eventDate.Date));

            foreach (DataRow row in events.Rows)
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

        public bool CreateEvent(string eventName, DateTime startDate, DateTime endDate, DateTime startTime, DateTime endTime, int courtId, int ownerUserId, string description, decimal registrationFee)
        {
            EnsureEventsTable();

            const string query = @"INSERT INTO tblEvents
                                   (EventName, EventDate, EndDate, StartTime, EndTime, Description, CourtID, OwnerUserID, CreatedAt, RegistrationFee, Status)
                                   VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, 'Active')";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.VarWChar) { Value = eventName.Trim() },
                new OleDbParameter("?", OleDbType.Date) { Value = startDate.Date },
                new OleDbParameter("?", OleDbType.Date) { Value = endDate.Date },
                new OleDbParameter("?", OleDbType.Date) { Value = startTime },
                new OleDbParameter("?", OleDbType.Date) { Value = endTime },
                new OleDbParameter("?", OleDbType.LongVarWChar) { Value = description.Trim() },
                new OleDbParameter("?", OleDbType.Integer) { Value = courtId },
                new OleDbParameter("?", OleDbType.Integer) { Value = ownerUserId },
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now },
                new OleDbParameter("?", OleDbType.Currency) { Value = registrationFee });

            return rows > 0;
        }

        public bool CreateEvent(string eventName, DateTime eventDate, DateTime startTime, DateTime endTime, int courtId, int ownerUserId, string description)
        {
            return CreateEvent(eventName, eventDate, eventDate, startTime, endTime, courtId, ownerUserId, description, 0m);
        }

        public bool DeleteEvent(int eventId, int ownerUserId)
        {
            if (!databaseManager.TableExists("tblEvents"))
            {
                return false;
            }

            const string query = "DELETE FROM tblEvents WHERE EventID = ? AND OwnerUserID = ? AND Status = 'Canceled'";
            return databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", eventId),
                new OleDbParameter("?", ownerUserId)) > 0;
        }

        public bool CancelEvent(int eventId, int ownerUserId)
        {
            EnsureEventsTable();

            const string query = "UPDATE tblEvents SET Status = 'Canceled' WHERE EventID = ? AND OwnerUserID = ?";
            return databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.Integer) { Value = eventId },
                new OleDbParameter("?", OleDbType.Integer) { Value = ownerUserId }) > 0;
        }

        public DataTable GetEventsForRange(DateTime startDate, DateTime endDate, int? ownerUserId = null)
        {
            if (!databaseManager.TableExists("tblEvents"))
            {
                return new DataTable();
            }

            string query = @"SELECT e.EventID,
                                    e.EventName,
                                    e.EventDate,
                                    e.EndDate,
                                    e.StartTime,
                                    e.EndTime,
                                    e.Description,
                                    e.RegistrationFee,
                                    e.Status,
                                    e.CourtID,
                                    e.OwnerUserID,
                                    c.CourtName
                             FROM tblEvents AS e
                             INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                             WHERE e.EventDate <= ?
                             AND (e.EndDate >= ? OR (e.EndDate IS NULL AND e.EventDate >= ?))
                             AND (e.Status IS NULL OR e.Status <> 'Canceled')";

            List<OleDbParameter> parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", endDate.Date),
                new OleDbParameter("?", startDate.Date),
                new OleDbParameter("?", startDate.Date)
            };

            if (ownerUserId.HasValue)
            {
                query += " AND e.OwnerUserID = ?";
                parameters.Add(new OleDbParameter("?", ownerUserId.Value));
            }

            query += " ORDER BY e.EventDate ASC, e.StartTime ASC, e.EventID ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public DataTable GetEventsForOwner(int ownerUserId)
        {
            EnsureEventsTable();

            const string query = @"SELECT e.EventID,
                                          e.EventName,
                                          e.EventDate,
                                          e.EndDate,
                                          e.StartTime,
                                          e.EndTime,
                                          e.Description,
                                          e.RegistrationFee,
                                          e.Status,
                                          e.CourtID,
                                          e.OwnerUserID,
                                          c.CourtName
                                   FROM tblEvents AS e
                                   INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                                   WHERE e.OwnerUserID = ?
                                   ORDER BY e.EventDate DESC, e.StartTime DESC, e.EventID DESC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", ownerUserId));
        }

        public DataTable GetAvailableEvents(int? cityId = null, int? barangayId = null, string? courtType = null)
        {
            EnsureEventsTable();

            string query = @"SELECT e.EventID,
                                          e.EventName,
                                          e.EventDate,
                                          e.EndDate,
                                          e.StartTime,
                                          e.EndTime,
                                          e.Description,
                                          e.RegistrationFee,
                                          e.Status,
                                          e.CourtID,
                                          e.OwnerUserID,
                                          c.CourtName,
                                          c.CourtType,
                                          c.QrCodePath
                                   FROM tblEvents AS e
                                   INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                                   WHERE (e.Status IS NULL OR e.Status <> 'Canceled')
                                   AND (e.EndDate >= ? OR (e.EndDate IS NULL AND e.EventDate >= ?))";

            List<OleDbParameter> parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", DateTime.Today),
                new OleDbParameter("?", DateTime.Today)
            };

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

            query += " ORDER BY e.EventDate ASC, e.StartTime ASC, e.EventID ASC";

            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public DataTable GetEventDetails(int eventId)
        {
            EnsureEventsTable();

            const string query = @"SELECT e.EventID,
                                          e.EventName,
                                          e.EventDate,
                                          e.EndDate,
                                          e.StartTime,
                                          e.EndTime,
                                          e.Description,
                                          e.RegistrationFee,
                                          e.Status,
                                          e.CourtID,
                                          e.OwnerUserID,
                                          c.CourtName,
                                          c.CourtType
                                   FROM tblEvents AS e
                                   INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                                   WHERE e.EventID = ?";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", eventId));
        }

        public DataTable GetParticipantsForEvent(int eventId)
        {
            EnsureEventParticipantsTable();

            const string query = @"SELECT ParticipantName, CreatedAt, UserID, PaymentMode, AmountPaid, Status
                                   FROM tblEventParticipants
                                   WHERE EventID = ?
                                   AND (Status IS NULL OR Status <> 'Cancelled')
                                   ORDER BY CreatedAt DESC, ParticipantName ASC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", eventId));
        }

        public bool RegisterParticipant(int eventId, string participantName, int? userId, string paymentMode, decimal amountPaid)
        {
            EnsureEventParticipantsTable();

            const string query = @"INSERT INTO tblEventParticipants
                                   (EventID, ParticipantName, CreatedAt, UserID, PaymentMode, AmountPaid, Status)
                                   VALUES (?, ?, ?, ?, ?, ?, 'Registered')";

            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.Integer) { Value = eventId },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = participantName },
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now },
                new OleDbParameter("?", OleDbType.Integer) { Value = userId.HasValue ? userId.Value : DBNull.Value },
                new OleDbParameter("?", OleDbType.VarWChar) { Value = paymentMode },
                new OleDbParameter("?", OleDbType.Currency) { Value = amountPaid });

            return rows > 0;
        }

        public DataTable GetRegistrationsForUser(int? userId, string username)
        {
            EnsureEventsTable();

            string query = @"SELECT p.ParticipantID,
                                    p.EventID,
                                    p.ParticipantName,
                                    p.CreatedAt,
                                    p.UserID,
                                    p.PaymentMode,
                                    p.AmountPaid,
                                    p.Status,
                                    p.CancelledAt,
                                    p.CancelledBy,
                                    e.EventName,
                                    e.EventDate,
                                    e.EndDate,
                                    e.StartTime,
                                    e.EndTime,
                                    e.Description,
                                    e.CourtID,
                                    e.OwnerUserID,
                                    c.OwnerUserID AS CourtOwnerUserID,
                                    e.Status AS EventStatus,
                                    c.CourtName,
                                    c.CourtType
                             FROM (tblEventParticipants AS p
                             INNER JOIN tblEvents AS e ON p.EventID = e.EventID)
                             INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                             WHERE ";

            if (userId.HasValue)
            {
                query += "p.UserID = ?";
                query += " ORDER BY p.CreatedAt DESC, p.ParticipantID DESC";
                return databaseManager.ExecuteQuery(query, new OleDbParameter("?", userId.Value));
            }

            query += "p.ParticipantName = ?";
            query += " ORDER BY p.CreatedAt DESC, p.ParticipantID DESC";
            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", username));
        }

        public DataTable GetRegisteredEventsForUserRange(int? userId, string username, DateTime startDate, DateTime endDate)
        {
            EnsureEventsTable();

            string query = @"SELECT p.ParticipantID,
                                    p.EventID,
                                    p.ParticipantName,
                                    p.UserID,
                                    p.PaymentMode,
                                    p.AmountPaid,
                                    p.Status AS RegistrationStatus,
                                    e.EventName,
                                    e.EventDate,
                                    e.EndDate,
                                    e.StartTime,
                                    e.EndTime,
                                    e.Description,
                                    e.CourtID,
                                    e.OwnerUserID,
                                    c.OwnerUserID AS CourtOwnerUserID,
                                    e.Status AS EventStatus,
                                    c.CourtName
                             FROM (tblEventParticipants AS p
                             INNER JOIN tblEvents AS e ON p.EventID = e.EventID)
                             INNER JOIN tblCourts AS c ON e.CourtID = c.CourtID
                             WHERE e.EventDate <= ?
                             AND (e.EndDate >= ? OR (e.EndDate IS NULL AND e.EventDate >= ?))
                             AND (e.Status IS NULL OR e.Status <> 'Canceled')
                             AND (p.Status IS NULL OR p.Status <> 'Cancelled')
                             AND ";

            List<OleDbParameter> parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", endDate.Date),
                new OleDbParameter("?", startDate.Date),
                new OleDbParameter("?", startDate.Date)
            };

            if (userId.HasValue)
            {
                query += "p.UserID = ?";
                parameters.Add(new OleDbParameter("?", userId.Value));
            }
            else
            {
                query += "p.ParticipantName = ?";
                parameters.Add(new OleDbParameter("?", username));
            }

            query += " ORDER BY e.EventDate ASC, e.StartTime ASC, e.EventID ASC";
            return databaseManager.ExecuteQuery(query, parameters.ToArray());
        }

        public bool CancelRegistration(int participantId, int? userId, string username)
        {
            EnsureEventParticipantsTable();

            string query = @"UPDATE tblEventParticipants
                             SET Status = 'Cancelled', CancelledAt = ?, CancelledBy = 'Client'
                             WHERE ParticipantID = ?
                             AND (Status IS NULL OR Status <> 'Cancelled')
                             AND ";

            List<OleDbParameter> parameters = new List<OleDbParameter>
            {
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now },
                new OleDbParameter("?", OleDbType.Integer) { Value = participantId }
            };

            if (userId.HasValue)
            {
                query += "UserID = ?";
                parameters.Add(new OleDbParameter("?", OleDbType.Integer) { Value = userId.Value });
            }
            else
            {
                query += "ParticipantName = ?";
                parameters.Add(new OleDbParameter("?", OleDbType.VarWChar) { Value = username });
            }

            return databaseManager.ExecuteNonQuery(query, parameters.ToArray()) > 0;
        }

        public DataTable GetPhotosForEvent(int eventId)
        {
            EnsureEventPhotosTable();

            const string query = @"SELECT EventPhotoID, EventID, PhotoPath
                                   FROM tblEventPhotos
                                   WHERE EventID = ?
                                   ORDER BY EventPhotoID DESC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", eventId));
        }

        public DataTable GetPhotoForEvent(int eventId)
        {
            EnsureEventPhotosTable();

            const string query = @"SELECT TOP 1 EventPhotoID, EventID, PhotoPath
                                   FROM tblEventPhotos
                                   WHERE EventID = ?
                                   ORDER BY EventPhotoID DESC";

            return databaseManager.ExecuteQuery(query, new OleDbParameter("?", eventId));
        }

        public bool AddEventPhoto(int eventId, string photoPath)
        {
            EnsureEventPhotosTable();

            const string query = "INSERT INTO tblEventPhotos (EventID, PhotoPath, UploadedAt) VALUES (?, ?, ?)";
            int rows = databaseManager.ExecuteNonQuery(
                query,
                new OleDbParameter("?", OleDbType.Integer) { Value = eventId },
                new OleDbParameter("?", OleDbType.LongVarWChar) { Value = photoPath },
                new OleDbParameter("?", OleDbType.Date) { Value = DateTime.Now });

            return rows > 0;
        }

        public bool SetEventPhoto(int eventId, string photoPath)
        {
            EnsureEventPhotosTable();
            DeleteEventPhotosForEvent(eventId);
            return AddEventPhoto(eventId, photoPath);
        }

        public bool DeleteEventPhotosForEvent(int eventId)
        {
            EnsureEventPhotosTable();

            const string query = "DELETE FROM tblEventPhotos WHERE EventID = ?";
            databaseManager.ExecuteNonQuery(query, new OleDbParameter("?", OleDbType.Integer) { Value = eventId });
            return true;
        }
    }
}
