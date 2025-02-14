using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Model
{
    [Obsolete("Больше не используется", true)]
    internal class DBConnection
    {
        internal static string connectionStr = @"Server=localhost; Port=5433; DataBase=MediaPlayer; User Id=postgres; Password=topsecret;";
    }
}
