namespace DecodingVoyager;

internal sealed record Frame(int Width, int Height, byte[] Pixels, double Pitch, int YOffset);

internal static class Decoder
{
    public static Frame Decode(short[] samples, Scan scan, int start, int? yOffset = null, bool raw = false)
    {
        int width = scan.Width;
        var region = Slice(samples, start, width * scan.LineLength);
        double pitch = RefinePitch(region, scan.LineLength);
        int rows = (int)Math.Round(pitch);
        int offset = yOffset ?? -FindEdge(region, pitch, rows);
        int length = (int)Math.Round((width - 1) * pitch) + rows;


        region = Slice(samples, start - offset, length);

        // Clip isolated spikes at each end of the brightness range.
        var levels = region.ToArray();
        Array.Sort(levels);
        int trim = levels.Length / 100;
        int low = levels[trim];
        int high = levels[^(trim + 1)];

        if (low == high)
        { 
            throw new InvalidDataException("The selected section contains no contrast.");
        }

        // Aspect ratio is just a choice of the user really.
        int height = raw ? rows : (int)Math.Round(width * 0.75);
        var pixels = new byte[checked(width * height)];

        for (int x = 0; x < width; x++)
        {
            int column = (int)Math.Round(x * pitch);

            for (int y = 0; y < height; y++)
            {
                int row = (int)((long)y * rows / height);
                int value = region[column + row];
                pixels[y * width + x] = (byte)Math.Clamp((high - value) * 255 / (high - low), 0, 255);
            }
        }
        return new Frame(width, height, pixels, pitch, offset);
    }

    private static ReadOnlySpan<short> Slice(short[] samples, int start, int length)
    {
        if (start < 0 || start > samples.Length - length)
        {
            throw new InvalidDataException("Choose a time and offset with room for a complete picture.");
        }

        return samples.AsSpan(start, length);
    }

    // Measuring several columns at once reveals fractional changes in playback speed.
    private static double RefinePitch(ReadOnlySpan<short> region, int line)
    {
        int columns = Math.Min(32, region.Length / line / 2);
        int centre = line * columns;
        int radius = line / 4;
        long best = long.MinValue;
        int bestLag = centre;

        for (int lag = centre - radius; lag <= centre + radius; lag++)
        {
            long score = Scan.Dot(region, lag, 8);

            if (score > best)
            {
                best = score;
                bestLag = lag;
            }
        }
        return (double)bestLag / columns;
    }

    // Find the strongest stripe shared by the columns and place it at the edge.
    private static int FindEdge(ReadOnlySpan<short> region, double pitch, int rows)
    {
        var profile = new long[rows];

        for (int x = 0; x * pitch <= region.Length - rows; x++)
        {
            int column = (int)Math.Round(x * pitch);

            for (int y = 0; y < rows; y++)
            {
                profile[y] += region[column + y];
            }
        }
        return Array.IndexOf(profile, profile.Max());
    }
}
