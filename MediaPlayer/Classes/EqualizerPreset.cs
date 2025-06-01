using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Classes
{
    public class EqualizerPreset : INotifyPropertyChanged
    {
        float gainDB1 = 0;
        float gainDB2 = 0;
        float gainDB3 = 0;
        float gainDB4 = 0;
        float gainDB5 = 0;
        float gainDB6 = 0;
        float gainDB7 = 0;
        float gainDB8 = 0;
        float gainDB9 = 0;

        public int Id { get; set; }
        public string? Name { get; set; }
        public float GainDB1 
        { 
            get
            {
                return gainDB1;
            }
            set
            {
                gainDB1 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB2
        {
            get
            {
                return gainDB2;
            }
            set
            {
                gainDB2 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB3
        {
            get
            {
                return gainDB3;
            }
            set
            {
                gainDB3 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB4
        {
            get
            {
                return gainDB4;
            }
            set
            {
                gainDB4 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB5
        {
            get
            {
                return gainDB5;
            }
            set
            {
                gainDB5 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB6
        {
            get
            {
                return gainDB6;
            }
            set
            {
                gainDB6 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB7
        {
            get
            {
                return gainDB7;
            }
            set
            {
                gainDB7 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB8
        {
            get
            {
                return gainDB8;
            }
            set
            {
                gainDB8 = value;
                OnPropertyChanged();
            }
        }
        public float GainDB9
        {
            get
            {
                return gainDB9;
            }
            set
            {
                gainDB9 = value;
                OnPropertyChanged();
            }
        }

        public EqualizerPreset(string? name, float gainDB1, float gainDB2, float gainDB3, float gainDB4, float gainDB5, float gainDB6, float gainDB7, float gainDB8, float gainDB9)
        {
            Name = name;
            GainDB1 = gainDB1;
            GainDB2 = gainDB2;
            GainDB3 = gainDB3;
            GainDB4 = gainDB4;
            GainDB5 = gainDB5;
            GainDB6 = gainDB6;
            GainDB7 = gainDB7;
            GainDB8 = gainDB8;
            GainDB9 = gainDB9;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
