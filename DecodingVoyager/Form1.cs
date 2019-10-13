using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DecodingVoyager
{
    public partial class Form1 : Form
    {
        private int sampleRate;
        private string imageName = "";

        private sealed class Channel
        {
            public string Name { get; }
            public short[] Samples { get; }
            public Scan Layout { get; }

            public Channel(string name, short[] samples, Scan layout)
            {
                Name = name;
                Samples = samples;
                Layout = layout;
            }
        }

        private Channel Current => channel_comboBox.SelectedItem as Channel;

        public Form1()
        {
            InitializeComponent();
            channel_comboBox.DisplayMember = nameof(Channel.Name);
        }

        private async void LoadRecording(object sender, EventArgs e)
        {
            Status_label.Text = "Looking for repeating scan lines...";
            UseWaitCursor = true;

            try
            {
                string path = Settings.PathFor("AudioFile");
                var audio = await Task.Run(() => Recording.Read(path));

                sampleRate = audio.SampleRate;

                var results = new List<Channel>();

                for (int i = 0; i < audio.Channels.Length; i++)
                {
                    if (IsDisposed)
                    {
                        return;
                    }

                    var samples = audio.Channels[i];
                    string name = audio.Channels.Length == 1 ? "Mono" : i == 0 ? "Left" : "Right";

                    try
                    {
                        var scan = await Task.Run(() => Scan.Analyse(samples));
                        results.Add(new Channel(name, samples, scan));
                    }
                    catch (InvalidDataException ex) when (audio.Channels.Length == 2)
                    {
                        if (IsDisposed)
                        {
                            return;
                        }

                        MessageBox.Show(this, $"{name} channel skipped. {ex.Message}", Text);
                    }
                }

                if (IsDisposed)
                {
                    return;
                }

                if (results.Count == 0)
                {
                    throw new InvalidDataException("No pictures found.");
                }

                channel_comboBox.Items.AddRange(results.ToArray());
                channel_comboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                if (IsDisposed)
                {
                    return;
                }

                MessageBox.Show(this, $"Check AudioFile in App.config.\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                }
            }
        }

        private void channel_comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Selections_listBox.Items.Clear();
            var channel = Current;
            Decode_btn.Enabled = channel != null;

            if (channel == null)
            {
                ShowImage(null);
                return;
            }

            int available = channel.Samples.Length - channel.Layout.Width * channel.Layout.LineLength;
            seconds_numericUpDown.Maximum = (decimal)available / sampleRate;

            foreach (int start in channel.Layout.Starts)
            {
                Selections_listBox.Items.Add($"{Selections_listBox.Items.Count + 1:00}      {(double)start / sampleRate:0.000} s");
            }

            Selections_listBox.SelectedIndex = 0;
        }

        private void Selections_SelectedIndexChanged(object sender, EventArgs e)
        {
            var channel = Current;
            int index = Selections_listBox.SelectedIndex;

            if (channel == null || index < 0)
            {
                return;
            }

            seconds_numericUpDown.Value = (decimal)channel.Layout.Starts[index] / sampleRate;
            Decode();
        }

        private void autoAlign_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            yoffset_numericUpDown.Enabled = !autoAlign_checkBox.Checked;
        }

        private void rawHeight_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            Decode();
        }

        private void Decode_btn_Click(object sender, EventArgs e)
        {
            Decode();
        }

        private void Decode()
        {
            var channel = Current;

            if (channel == null)
            {
                return;
            }

            try
            {
                int start = (int)Math.Round(seconds_numericUpDown.Value * sampleRate);
                int index = Selections_listBox.SelectedIndex;

                if (index >= 0 && channel.Layout.Starts[index] != start)
                {
                    Selections_listBox.ClearSelected();
                }

                int? y = autoAlign_checkBox.Checked ? (int?)null : (int)yoffset_numericUpDown.Value;
                var frame = Decoder.Decode(channel.Samples, channel.Layout, start, y, rawHeight_checkBox.Checked);
                yoffset_numericUpDown.Value = frame.YOffset;
                ShowImage(BitmapWriter.Create(frame));

                imageName = $"{channel.Name}-{start}-y{frame.YOffset}-{frame.Width}x{frame.Height}.png";
                Status_label.Text = $"{channel.Layout.Starts.Length} frames    *    {frame.Pitch:0.00} samples per column    *    {frame.Width} x {frame.Height} px";
            }
            catch (Exception ex)
            {
                ShowImage(null);
                Status_label.Text = ex.Message;
            }
        }

        private void ShowImage(Bitmap image)
        {
            var previous = preview_pictureBox.Image;
            preview_pictureBox.Image = image;
            previous?.Dispose();
            Save_btn.Enabled = image != null;
        }

        private void Save_btn_Click(object sender, EventArgs e)
        {
            var image = preview_pictureBox.Image;

            if (image == null)
            {
                return;
            }

            try
            {
                string folder = Settings.PathFor("ImageDirectory");

                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, imageName);

                using (var file = new FileStream(path, FileMode.CreateNew))
                {
                    image.Save(file, ImageFormat.Png);
                }
                Status_label.Text = $"Saved {path}";
            }
            catch (Exception ex)
            {
                Status_label.Text = ex.Message;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            ShowImage(null);
        }
    }
}
