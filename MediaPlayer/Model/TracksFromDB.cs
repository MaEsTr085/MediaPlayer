using MediaPlayer.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MediaPlayer.Model
{
    [Obsolete("Больше не используется", true)]
    public class TracksFromDB
    {
        public static void AddMainFolder(string folder)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DBConnection.connectionStr))
                {
                    connection.Open();
                    string sqlQuery = "insert into public.\"MainTrackFolders\" (\"mainFolder\") values (@folder)";
                    NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);

                    command.Parameters.AddWithValue("folder", folder);

                    int i = command.ExecuteNonQuery();
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static string GetMainFolders()
        {
            string mainFolder = "";
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DBConnection.connectionStr))
                {
                    connection.Open();
                    string sqlQuery = "select \"mainFolder\" from public.\"MainTrackFolders\"";
                    NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);

                    NpgsqlDataReader reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            mainFolder = reader[0].ToString();
                        }
                        return mainFolder;
                    }
                    reader.Close();
                    return mainFolder;
                }
            }
            catch (NpgsqlException e)
            {
                MessageBox.Show(e.Message);
                return mainFolder;
            }
        }
    }
}
