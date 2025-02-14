using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    public class MainFolder
    {
        [Key]
        public int Id { get; set; }
        public string? Folder {  get; set; }
    }
}
