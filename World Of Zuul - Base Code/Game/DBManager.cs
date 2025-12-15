using System.Data;
using Microsoft.Data.Sqlite;

namespace World_Of_Zuul___Base_Code.Game {
    // Singleton class to handle database connection.
    internal class DBManager {

        // Single instance of the class.
        private static DBManager? _instance = null;
        private static SqliteConnection? _connection;
        
        // Private constructor, to prevent instantiation from outside the class.
        private DBManager() {}

        // Create a DBManager instance if one does not already exist
        public static DBManager GetInstance() {
            if (_instance == null) {
                _instance = new DBManager();
            }
            if (!_instance.IsConnected()) {
                _instance.Connect();
            }

            return _instance;
        }

        // Connect to SQLite database.
        public bool Connect() {
            // Create DB if it does not exist and connect to it.
            _connection = new SqliteConnection("Data Source=database.db");
            _connection.Open();

            // Create highscore table if it does not exist.
            string sql = "CREATE TABLE IF NOT EXISTS highscores (score INT)";
            SqliteCommand command = new SqliteCommand(sql, _connection);
            command.ExecuteNonQuery();

            // Return connection state.
            return IsConnected();
        }

        // Save highscore in the DB.
        public void SaveScore(uint score) {
            // Save score to DB
            string sql = "INSERT INTO highscores (score) VALUES (@score)";
            SqliteCommand command = new SqliteCommand(sql, _connection);
            command.Parameters.AddWithValue("@score", score);
            command.ExecuteNonQuery();
        }

        // Load highscore from the DB and save it to the player.
        public uint LoadHighscore() {
            // Return highscore for name
            string sql = "SELECT MAX(score) FROM highscores";
            SqliteCommand command = new SqliteCommand(sql, _connection);
            SqliteDataReader reader = command.ExecuteReader();

            // If data is found, return as a uint otherwise throw exception.
            if (reader.Read()) {
                return (uint) reader.GetInt32(0);
                }
            else {
                throw new Exception("Failed to read highscore.");
            }
            } 

        public bool IsConnected() {
        return _connection != null && _connection.State == ConnectionState.Open;
    }
    }
}