# Run the decoder

1. Put a 16-bit PCM WAV of the Golden Record picture data in this folder as `BSide.wav`. Git ignores WAV files. For a different location, set `AudioFile` in [App.config](../App.config) to the full path.
2. Open [DecodingVoyager.slnx](../../DecodingVoyager.slnx) on Windows with Visual Studio 2022 17.14 or later, the **.NET desktop development** workload and the **.NET 9 SDK**.
3. In a working copy of [Scan.cs](../Scan.cs), change `static const int window = 8192;` to `const int window = 8192;` inside `FindRepetition`. The archived source retains the original declaration. C# rejects the extra `static` modifier.
4. Restore NuGet packages and press **F5**. The build copies the WAV into the output folder. The app scans each channel separately.

Choose a channel and a time in the list to preview a picture. With the stereo recording used for this project, the first left-channel picture is a calibration circle at about 31.3 seconds.

To adjust the alignment, clear **Auto align**, change **y offset** and press **Decode**. **Raw height** shows one row per sample. **Save PNG** writes to `Pictures/Decoding Voyager` under the executable folder unless you change `ImageDirectory` in the configuration.
