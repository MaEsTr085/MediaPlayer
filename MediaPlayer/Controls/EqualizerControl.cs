using NAudio.Dsp;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer.Controls
{
    public class EqualizerBand
    {
        public float Frequency { get; set; }
        public float GainDB { get; set; }
        public float Bandwidth { get; set; }
    }


    public class EqualizerControl : ISampleProvider
    {
        private ISampleProvider source;
        private EqualizerBand[] bands;
        private BiQuadFilter[,] filters;
        private int channels;
        private bool needsUpdate;

        public EqualizerControl(ISampleProvider source, params EqualizerBand[] bands)
        {
            this.source = source;
            this.bands = bands;
            this.channels = source.WaveFormat.Channels;
            this.filters = new BiQuadFilter[channels, bands.Length];

            UpdateFilters();

            // Центральные частоты для полос эквалайзера (Гц)
            //frequencies = new float[] { 60, 170, 310, 600, 1000, 3000, 6000, 12000, 16000 };
        }

        private void UpdateFilters()
        {
            for (int ch = 0; ch < channels; ch++)
            {
                for (int band = 0; band < bands.Length; band++)
                {
                    filters[ch, band] = BiQuadFilter.PeakingEQ(
                        source.WaveFormat.SampleRate,
                        bands[band].Frequency,
                        bands[band].Bandwidth,
                        bands[band].GainDB
                    );
                }
            }
            needsUpdate = false;
        }

        public void SetBandGain(int bandIndex, float gainDB)
        {
            if (bandIndex < 0 || bandIndex >= bands.Length) return;

            bands[bandIndex].GainDB = gainDB;
            needsUpdate = true;
        }

        public void UpdateBand(int bandIndex, float frequency, float bandwidth, float gainDB)
        {
            if (bandIndex < 0 || bandIndex >= bands.Length) return;

            bands[bandIndex].Frequency = frequency;
            bands[bandIndex].Bandwidth = bandwidth;
            bands[bandIndex].GainDB = gainDB;
            needsUpdate = true;
        }

        public WaveFormat WaveFormat => source.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            if (needsUpdate)
            {
                UpdateFilters();
            }

            int samplesRead = source.Read(buffer, offset, count);

            for (int n = 0; n < samplesRead; n++)
            {
                int ch = n % channels;

                for (int band = 0; band < bands.Length; band++)
                {
                    buffer[offset + n] = filters[ch, band].Transform(buffer[offset + n]);
                }
            }

            return samplesRead;
        }
    }
}
