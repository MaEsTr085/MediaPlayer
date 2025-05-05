using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    [PrimaryKey(nameof(PlaylistId), nameof(TrackId))]
    public class TracksInPlaylist
    {
        public int PlaylistId { get; set; }
        public int TrackId { get; set; }
        public int TrackPositionInPlaylist { get; set; }

        public TracksInPlaylist(int playlistId, int trackId, int trackPositionInPlaylist)
        {
            PlaylistId = playlistId;
            TrackId = trackId;
            TrackPositionInPlaylist = trackPositionInPlaylist;
        }

        public TracksInPlaylist() { }
    }
}
