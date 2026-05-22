using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace City_Courts
{
    internal class CourtPhotoManager
    {
        private readonly DatabaseManager databaseManager = new DatabaseManager();

        public void EnsureCourtPhotosTable()
        {
            if (databaseManager.TableExists("tblCourtPhotos"))
            {
                return;
            }

            databaseManager.ExecuteNonQuery(
                @"CREATE TABLE tblCourtPhotos (
                    CourtPhotoID AUTOINCREMENT PRIMARY KEY,
                    CourtID INTEGER NOT NULL,
                    PhotoPath LONGTEXT NOT NULL,
                    UploadedAt DATETIME
                )");
        }

        public List<CourtPhoto> GetPhotosForCourt(int courtId)
        {
            const string query = @"SELECT CourtPhotoID, CourtID, PhotoPath
                                   FROM tblCourtPhotos
                                   WHERE CourtID = ?
                                   ORDER BY CourtPhotoID DESC";

            DataTable dataTable = databaseManager.ExecuteQuery(query, new OleDbParameter("?", courtId));
            List<CourtPhoto> photos = new List<CourtPhoto>();

            foreach (DataRow row in dataTable.Rows)
            {
                photos.Add(new CourtPhoto
                {
                    CourtPhotoID = Convert.ToInt32(row["CourtPhotoID"]),
                    CourtID = Convert.ToInt32(row["CourtID"]),
                    PhotoPath = row["PhotoPath"]?.ToString() ?? string.Empty
                });
            }

            return photos;
        }

        public bool AddPhoto(int courtId, string photoPath)
        {
            const string query = "INSERT INTO tblCourtPhotos (CourtID, PhotoPath, UploadedAt) VALUES (?, ?, ?)";

            OleDbParameter courtIdParameter = new OleDbParameter("?", OleDbType.Integer)
            {
                Value = courtId
            };
            OleDbParameter photoPathParameter = new OleDbParameter("?", OleDbType.LongVarWChar)
            {
                Value = photoPath
            };
            OleDbParameter uploadedAtParameter = new OleDbParameter("?", OleDbType.Date)
            {
                Value = DateTime.Now
            };

            int rows = databaseManager.ExecuteNonQuery(
                query,
                courtIdParameter,
                photoPathParameter,
                uploadedAtParameter);

            return rows > 0;
        }

        public CourtPhoto? GetPhoto(int courtPhotoId)
        {
            const string query = @"SELECT CourtPhotoID, CourtID, PhotoPath
                                   FROM tblCourtPhotos
                                   WHERE CourtPhotoID = ?";

            DataTable dataTable = databaseManager.ExecuteQuery(query, new OleDbParameter("?", courtPhotoId));
            if (dataTable.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dataTable.Rows[0];
            return new CourtPhoto
            {
                CourtPhotoID = Convert.ToInt32(row["CourtPhotoID"]),
                CourtID = Convert.ToInt32(row["CourtID"]),
                PhotoPath = row["PhotoPath"]?.ToString() ?? string.Empty
            };
        }

        public bool DeletePhoto(int courtPhotoId)
        {
            const string query = "DELETE FROM tblCourtPhotos WHERE CourtPhotoID = ?";
            int rows = databaseManager.ExecuteNonQuery(query, new OleDbParameter("?", courtPhotoId));
            return rows > 0;
        }

        public void DeletePhotosForCourt(int courtId)
        {
            const string query = "DELETE FROM tblCourtPhotos WHERE CourtID = ?";
            databaseManager.ExecuteNonQuery(query, new OleDbParameter("?", courtId));
        }
    }
}
