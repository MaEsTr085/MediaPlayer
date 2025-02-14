using MediaPlayer.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MediaPlayer.Model
{
    [Obsolete("Больше не используется", true)]
    public class RadioStationsFromDB
    {
        public static void AddRadioStation(RadioStation radio)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(DBConnection.connectionStr))
                {
                    connection.Open();
                    string sqlQuery = "insert into public.\"RadioStations\" (\"idRadioStation\", \"radioStationName\", \"radioStationUrl\", \"genre\", \"favicon\") " +
                        "values (@folder)";
                    NpgsqlCommand command = new NpgsqlCommand(sqlQuery, connection);

                    //command.Parameters.AddWithValue("folder", folder);

                    int i = command.ExecuteNonQuery();
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
