using System;
using System.IO;
using NAudio.Wave;

namespace DecodingVoyager
{
    internal sealed class Recording
    {
        public int SampleRate { get; }
        public short[][] Channels { get; }

        private Recording(int sampleRate, short[][] channels)
        {
            SampleRate = sampleRate;
            Channels = channels;
        }

        public static Recording Read(string path)
        {
            using (var reader = new WaveFileReader(path))
            {
                var format = reader.WaveFormat;
                if (format.Encoding != WaveFormatEncoding.Pcm || format.BitsPerSample != 16 ||
                    format.SampleRate <= 0 || format.Channels < 1 || format.Channels > 2 ||
                    format.BlockAlign != sizeof(short) * format.Channels)
                {
                    throw new InvalidDataException("Choose a mono or stereo 16-bit PCM WAV file.");
                }

                long sampleCount = reader.Length / format.BlockAlign;
                if (sampleCount <= 0 || reader.Length % format.BlockAlign != 0 ||
                    sampleCount > int.MaxValue / sizeof(short))
                {
                    throw new InvalidDataException("Invalid WAV length.");
                }

                // Each stereo channel holds a separate set of pictures.
                var channels = new short[format.Channels][];
                for (int c = 0; c < channels.Length; c++)
                {
                    channels[c] = new short[(int)sampleCount];
                }

                var buffer = new byte[64 * 1024];
                int frame = 0;
                while (frame < sampleCount)
                {
                    int count = (int)Math.Min(buffer.Length, (sampleCount - frame) * format.BlockAlign);
                    int filled = 0;
                    while (filled < count)
                    {
                        int read = reader.Read(buffer, filled, count - filled);
                        if (read == 0)
                            throw new InvalidDataException("Unexpected end of WAV data.");
                        filled += read;
                    }

                    for (int i = 0; i < count; frame++)
                    {
                        for (int c = 0; c < channels.Length; c++, i += 2)
                        {
                            channels[c][frame] = BitConverter.ToInt16(buffer, i);
                        }
                    }
                }
                return new Recording(format.SampleRate, channels);
            }
        }
    }
}
