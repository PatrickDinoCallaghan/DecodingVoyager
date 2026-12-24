using NAudio.Wave;

namespace DecodingVoyager;

internal sealed record Recording(int SampleRate, short[][] Channels)
{
    public static Recording Read(string path)
    {
        using (var reader = new WaveFileReader(path))
        {
            var format = reader.WaveFormat;

            if (format.Encoding != WaveFormatEncoding.Pcm || format.BitsPerSample != 16 || format.SampleRate <= 0 || format.Channels is < 1 or > 2 || format.BlockAlign != sizeof(short) * format.Channels)
            {
                throw new InvalidDataException("Choose a mono or stereo 16-bit PCM WAV file.");
            }

            if (reader.Length == 0 || reader.Length % format.BlockAlign != 0 || reader.SampleCount > Array.MaxLength)
            {
                throw new InvalidDataException("Invalid WAV length.");
            }

            // Each stereo channel holds a separate set of pictures.
            var channels = new short[format.Channels][];

            for (int c = 0; c < channels.Length; c++)
            {
                channels[c] = new short[reader.SampleCount];
            }

            var buffer = new byte[64 * 1024];
            int frame = 0;

            while (reader.Position < reader.Length)
            {
                int count = (int)Math.Min(buffer.Length, reader.Length - reader.Position);

                reader.ReadExactly(buffer, 0, count);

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
