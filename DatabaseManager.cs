using System;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace City_Courts
{
    internal class DatabaseManager
    {
        private readonly string connectionString;

        public DatabaseManager()
        {
            string databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CourtSystem.accdb");

            if (!File.Exists(databasePath))
            {
                databasePath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\CourtSystem.accdb"));
            }

            connectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={databasePath};";
        }

        public DataTable ExecuteQuery(string query, params OleDbParameter[] parameters)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                OleDbCommand cmd = new OleDbCommand(query, conn);

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        public int ExecuteNonQuery(string query, params OleDbParameter[] parameters)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                OleDbCommand cmd = new OleDbCommand(query, conn);

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                return cmd.ExecuteNonQuery();
            }
        }

        public object? ExecuteScalar(string query, params OleDbParameter[] parameters)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                OleDbCommand cmd = new OleDbCommand(query, conn);

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                return cmd.ExecuteScalar();
            }
        }

        public bool ColumnExists(string tableName, string columnName)
        {
            if (!TableExists(tableName))
            {
                return false;
            }

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                using OleDbCommand cmd = new OleDbCommand($"SELECT * FROM [{tableName}] WHERE 1 = 0", conn);
                using OleDbDataReader reader = cmd.ExecuteReader(CommandBehavior.SchemaOnly);
                DataTable? schemaTable = reader?.GetSchemaTable();

                if (schemaTable == null)
                {
                    return false;
                }

                foreach (DataRow row in schemaTable.Rows)
                {
                    if (string.Equals(row["ColumnName"]?.ToString(), columnName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool TableExists(string tableName)
        {
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                DataTable? schema = conn.GetOleDbSchemaTable(
                    OleDbSchemaGuid.Tables,
                    new object?[] { null, null, tableName, "TABLE" });

                if (schema == null)
                {
                    return false;
                }

                foreach (DataRow row in schema.Rows)
                {
                    if (string.Equals(row["TABLE_NAME"]?.ToString(), tableName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }
        }
    }
}
