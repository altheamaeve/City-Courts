using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Text;

namespace City_Courts
{
    internal class UserManager
    {
        DatabaseManager db = new DatabaseManager();
        private static readonly HashSet<string> AllowedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Admin",
            "Client"
        };

        public void EnsurePhoneNumberColumn()
        {
            if (!db.ColumnExists("tblUsers", "PhoneNumber"))
            {
                db.ExecuteNonQuery("ALTER TABLE tblUsers ADD COLUMN PhoneNumber TEXT(30)");
            }
        }

        public (bool success, string role, int userID) Login(string username, string password)
        {
            string query = "SELECT * FROM tblUsers WHERE Username = ? AND [Password] = ?";

            var dt = db.ExecuteQuery(query,
                new OleDbParameter("?", username),
                new OleDbParameter("?", password));

            if (dt.Rows.Count > 0)
            {
                string role = dt.Rows[0]["Role"]?.ToString() ?? "Client";
                int userID = Convert.ToInt32(dt.Rows[0]["UserID"]);

                return (true, role, userID);
            }

            return (false, "", -1);
        }

        public bool Register(string username, string password, string role = "Client")
        {
            if (!AllowedRoles.Contains(role))
            {
                return false;
            }

            string check = "SELECT * FROM tblUsers WHERE Username = ?";

            var dt = db.ExecuteQuery(check,
                new OleDbParameter("?", username));

            if (dt.Rows.Count > 0)
                return false;

            string insert = "INSERT INTO tblUsers (Username, [Password], Role) VALUES (?, ?, ?)";

            int rows = db.ExecuteNonQuery(insert,
                new OleDbParameter("?", username),
                new OleDbParameter("?", password),
                new OleDbParameter("?", role));

            return rows > 0;
        }

        public string GetPhoneNumber(int userId)
        {
            object? result = db.ExecuteScalar(
                "SELECT PhoneNumber FROM tblUsers WHERE UserID = ?",
                new OleDbParameter("?", userId));

            return result?.ToString() ?? string.Empty;
        }

        public bool UpdatePhoneNumber(int userId, string phoneNumber)
        {
            int rows = db.ExecuteNonQuery(
                "UPDATE tblUsers SET PhoneNumber = ? WHERE UserID = ?",
                new OleDbParameter("?", phoneNumber.Trim()),
                new OleDbParameter("?", userId));

            return rows > 0;
        }
    }
}
