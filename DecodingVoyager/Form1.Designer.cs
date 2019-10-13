using System.Drawing;
using System.Windows.Forms;

namespace DecodingVoyager
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Selections_listBox = new ListBox();
            panel1 = new Panel();
            preview_pictureBox = new PictureBox();
            channel_comboBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            yoffset_numericUpDown = new NumericUpDown();
            seconds_numericUpDown = new NumericUpDown();
            autoAlign_checkBox = new CheckBox();
            rawHeight_checkBox = new CheckBox();
            Decode_btn = new Button();
            Save_btn = new Button();
            statusStrip1 = new StatusStrip();
            Status_label = new ToolStripStatusLabel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)preview_pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)yoffset_numericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)seconds_numericUpDown).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Selections_listBox
            // 
            Selections_listBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Selections_listBox.FormattingEnabled = true;
            Selections_listBox.IntegralHeight = false;
            Selections_listBox.Location = new Point(0, 0);
            Selections_listBox.Name = "Selections_listBox";
            Selections_listBox.Size = new Size(140, 395);
            Selections_listBox.TabIndex = 0;
            Selections_listBox.SelectedIndexChanged += Selections_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(statusStrip1);
            panel1.Controls.Add(preview_pictureBox);
            panel1.Controls.Add(Selections_listBox);
            panel1.Location = new Point(0, 33);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 417);
            panel1.TabIndex = 7;
            // 
            // preview_pictureBox
            // 
            preview_pictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            preview_pictureBox.BackColor = Color.Black;
            preview_pictureBox.Location = new Point(140, 0);
            preview_pictureBox.Name = "preview_pictureBox";
            preview_pictureBox.Size = new Size(660, 395);
            preview_pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            preview_pictureBox.TabIndex = 1;
            preview_pictureBox.TabStop = false;
            // 
            // channel_comboBox
            // 
            channel_comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            channel_comboBox.FormattingEnabled = true;
            channel_comboBox.Location = new Point(55, 4);
            channel_comboBox.Name = "channel_comboBox";
            channel_comboBox.Size = new Size(74, 23);
            channel_comboBox.TabIndex = 0;
            channel_comboBox.SelectedIndexChanged += channel_comboBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 7);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 8;
            label1.Text = "channel:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(140, 7);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 9;
            label2.Text = "seconds:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(294, 7);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 10;
            label3.Text = "y offset:";
            // 
            // yoffset_numericUpDown
            // 
            yoffset_numericUpDown.Enabled = false;
            yoffset_numericUpDown.Location = new Point(347, 4);
            yoffset_numericUpDown.Maximum = 10000;
            yoffset_numericUpDown.Minimum = -10000;
            yoffset_numericUpDown.Name = "yoffset_numericUpDown";
            yoffset_numericUpDown.Size = new Size(70, 23);
            yoffset_numericUpDown.TabIndex = 2;
            // 
            // seconds_numericUpDown
            // 
            seconds_numericUpDown.DecimalPlaces = 3;
            seconds_numericUpDown.Increment = 0.01M;
            seconds_numericUpDown.Location = new Point(197, 4);
            seconds_numericUpDown.Name = "seconds_numericUpDown";
            seconds_numericUpDown.Size = new Size(86, 23);
            seconds_numericUpDown.TabIndex = 1;
            // 
            // autoAlign_checkBox
            // 
            autoAlign_checkBox.AutoSize = true;
            autoAlign_checkBox.Checked = true;
            autoAlign_checkBox.CheckState = CheckState.Checked;
            autoAlign_checkBox.Location = new Point(431, 6);
            autoAlign_checkBox.Name = "autoAlign_checkBox";
            autoAlign_checkBox.Size = new Size(82, 19);
            autoAlign_checkBox.TabIndex = 3;
            autoAlign_checkBox.Text = "Auto align";
            autoAlign_checkBox.UseVisualStyleBackColor = true;
            autoAlign_checkBox.CheckedChanged += autoAlign_checkBox_CheckedChanged;
            // 
            // rawHeight_checkBox
            // 
            rawHeight_checkBox.AutoSize = true;
            rawHeight_checkBox.Location = new Point(524, 6);
            rawHeight_checkBox.Name = "rawHeight_checkBox";
            rawHeight_checkBox.Size = new Size(86, 19);
            rawHeight_checkBox.TabIndex = 4;
            rawHeight_checkBox.Text = "Raw height";
            rawHeight_checkBox.UseVisualStyleBackColor = true;
            rawHeight_checkBox.CheckedChanged += rawHeight_checkBox_CheckedChanged;
            // 
            // Decode_btn
            // 
            Decode_btn.Enabled = false;
            Decode_btn.Location = new Point(626, 3);
            Decode_btn.Name = "Decode_btn";
            Decode_btn.Size = new Size(75, 25);
            Decode_btn.TabIndex = 5;
            Decode_btn.Text = "Decode";
            Decode_btn.UseVisualStyleBackColor = true;
            Decode_btn.Click += Decode_btn_Click;
            // 
            // Save_btn
            // 
            Save_btn.Enabled = false;
            Save_btn.Location = new Point(707, 3);
            Save_btn.Name = "Save_btn";
            Save_btn.Size = new Size(84, 25);
            Save_btn.TabIndex = 6;
            Save_btn.Text = "Save PNG";
            Save_btn.UseVisualStyleBackColor = true;
            Save_btn.Click += Save_btn_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { Status_label });
            statusStrip1.Location = new Point(0, 395);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // Status_label
            // 
            Status_label.Name = "Status_label";
            Status_label.Size = new Size(785, 17);
            Status_label.Spring = true;
            Status_label.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AcceptButton = Decode_btn;
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Save_btn);
            Controls.Add(Decode_btn);
            Controls.Add(rawHeight_checkBox);
            Controls.Add(autoAlign_checkBox);
            Controls.Add(seconds_numericUpDown);
            Controls.Add(yoffset_numericUpDown);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(channel_comboBox);
            Controls.Add(panel1);
            MinimumSize = new Size(816, 400);
            Name = "Form1";
            Text = "Decoding Voyager";
            FormClosed += Form1_FormClosed;
            Shown += LoadRecording;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)preview_pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)yoffset_numericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)seconds_numericUpDown).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Selections_listBox;
        private Panel panel1;
        private PictureBox preview_pictureBox;
        private ComboBox channel_comboBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown yoffset_numericUpDown;
        private NumericUpDown seconds_numericUpDown;
        private CheckBox autoAlign_checkBox;
        private CheckBox rawHeight_checkBox;
        private Button Decode_btn;
        private Button Save_btn;
        private ToolStripStatusLabel Status_label;
        private StatusStrip statusStrip1;
    }
}
