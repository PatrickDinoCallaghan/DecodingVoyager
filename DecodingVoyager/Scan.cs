using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DecodingVoyager
{
    internal sealed class Scan
    {
        public int[] Starts { get; }
        public int LineLength { get; }
        public int Width { get; }

        private Scan(int[] starts, int lineLength, int width)
        {
            Starts = starts;
            LineLength = lineLength;
            Width = width;
        }

        public static Scan Analyse(short[] samples)
        {
            var (repeat, line) = FindRepetition(samples);
            int[] starts = FindStarts(samples, repeat, line);
            int width = FindWidth(samples, starts, line);
            int lastStart = samples.Length - width * line;
            return new Scan(starts.Where(s => s <= lastStart).ToArray(), line, width);
        }

        // Average autocorrelation across the recording so no one picture dominates.
        private static (int Repeat, int Line) FindRepetition(short[] samples)
        {
            const int window = 8192;

            var correlation = new double[window / 3];
            int step = Math.Max(window, samples.Length / 64);
            int count = 0;

            for (long start = 0; start <= samples.Length - window; start += step)
            {
                var block = new ArraySegment<short>(samples, (int)start, window);
                long energy = Dot(block, 0, 8);

                if (energy == 0)
                {
                    continue;
                }

                for (int lag = 1; lag < correlation.Length; lag++)
                {
                    correlation[lag] += (double)Dot(block, lag, 8) / energy;
                }
                count++;
            }

            // Alternating lines can make a multiple stronger than the first repeat.
            var peaks = Enumerable.Range(2, correlation.Length - 3)
                .Where(i => correlation[i] > correlation[i - 1] && correlation[i] >= correlation[i + 1])
                .ToArray();
            int repeat = peaks.Length == 0 ? 0 : peaks.OrderByDescending(i => correlation[i]).First();
            if (count == 0 || correlation[repeat] < 0.25 * count)
                throw new InvalidDataException("No strong repeating pattern found.");

            int first = peaks.First(i => correlation[i] >= 0.75 * correlation[repeat]);
            int lines = (int)Math.Round((double)repeat / first);
            return (repeat, (int)Math.Round((double)repeat / lines));
        }

        // Long stretches where the repeat reverses sign separate groups of scans.
        private static int[] FindStarts(short[] samples, int repeat, int line)
        {
            var breaks = new List<(int End, int Length)>();
            int length = 0;
            int window = 3 * line + repeat;
            for (int i = 0; i <= samples.Length - window; i += line)
            {
                if (Dot(new ArraySegment<short>(samples, i, window), repeat) < 0)
                    length++;
                else if (length > 0)
                {
                    breaks.Add((i + line + repeat / 2, length));
                    length = 0;
                }
            }

            int longest = breaks.Select(b => b.Length).DefaultIfEmpty().Max();
            var starts = breaks.Where(b => b.Length >= 0.75 * longest).Select(b => b.End).ToArray();
            if (starts.Length < 2)
                throw new InvalidDataException("Too few repeated breaks to estimate picture width.");
            return starts;
        }

        // At the end of a picture, neighbouring lines stop looking alike.
        // Align all candidate starts and look for the largest shared drop.
        private static int FindWidth(short[] samples, int[] starts, int line)
        {
            const int span = 16;
            int gap = starts.Zip(starts.Skip(1), (a, b) => b - a).Min();
            int columns = gap / line - 1;
            if (columns <= 2 * span)
                throw new InvalidDataException("Repeats are too short to form a picture.");

            var sums = new double[columns + 1];
            foreach (int start in starts)
            {
                if (start > samples.Length - gap) break;
                for (int x = 0; x < columns; x++)
                {
                    var pair = new ArraySegment<short>(samples, start + x * line, 2 * line);
                    long energy = Dot(pair, 0);
                    if (energy > 0) sums[x + 1] += 2.0 * Dot(pair, line) / energy;
                }
            }

            // Prefix sums let us compare equal spans on both sides of each candidate edge.
            for (int i = 1; i < sums.Length; i++)
                sums[i] += sums[i - 1];

            return Enumerable.Range(span, columns - 2 * span + 1)
                .OrderByDescending(x => 2 * sums[x] - sums[x - span] - sums[x + span])
                .First();
        }

        // Compare a window with a delayed copy of itself. A lag of zero gives its energy.
        public static long Dot(ArraySegment<short> samples, int lag, int stride = 1)
        {
            long sum = 0;
            short[] data = samples.Array;
            int end = samples.Offset + samples.Count - lag;
            for (int i = samples.Offset; i < end; i += stride)
                sum += (long)data[i] * data[i + lag];
            return sum;
        }
    }
}
