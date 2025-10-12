namespace testapp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.BTNopenfiles = new System.Windows.Forms.Button();
            this.CBXhashtype = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.BTNcalculatehash = new System.Windows.Forms.Button();
            this.TXTchecksum = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TXTfilepath = new System.Windows.Forms.Label();
            this.BTNcopyhash = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(53, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ay yo! Choose a file dawg";
            // 
            // BTNopenfiles
            // 
            this.BTNopenfiles.Location = new System.Drawing.Point(188, 42);
            this.BTNopenfiles.Name = "BTNopenfiles";
            this.BTNopenfiles.Size = new System.Drawing.Size(305, 23);
            this.BTNopenfiles.TabIndex = 1;
            this.BTNopenfiles.Text = "browse dem files";
            this.BTNopenfiles.UseVisualStyleBackColor = true;
            this.BTNopenfiles.Click += new System.EventHandler(this.BTNopenfiles_Click);
            // 
            // CBXhashtype
            // 
            this.CBXhashtype.FormattingEnabled = true;
            this.CBXhashtype.Items.AddRange(new object[] {
            "MD5",
            "SHA1",
            "SHA256"});
            this.CBXhashtype.Location = new System.Drawing.Point(188, 97);
            this.CBXhashtype.Name = "CBXhashtype";
            this.CBXhashtype.Size = new System.Drawing.Size(305, 21);
            this.CBXhashtype.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(83, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "coose yo hash algo";
            // 
            // BTNcalculatehash
            // 
            this.BTNcalculatehash.Location = new System.Drawing.Point(56, 144);
            this.BTNcalculatehash.Name = "BTNcalculatehash";
            this.BTNcalculatehash.Size = new System.Drawing.Size(437, 23);
            this.BTNcalculatehash.TabIndex = 4;
            this.BTNcalculatehash.Text = "make dat checksum baybay";
            this.BTNcalculatehash.UseVisualStyleBackColor = true;
            this.BTNcalculatehash.Click += new System.EventHandler(this.BTNcalculatehash_Click);
            // 
            // TXTchecksum
            // 
            this.TXTchecksum.Location = new System.Drawing.Point(12, 205);
            this.TXTchecksum.Multiline = true;
            this.TXTchecksum.Name = "TXTchecksum";
            this.TXTchecksum.Size = new System.Drawing.Size(776, 214);
            this.TXTchecksum.TabIndex = 5;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(540, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(238, 157);
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(629, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "swag ass cat";
            // 
            // TXTfilepath
            // 
            this.TXTfilepath.AutoSize = true;
            this.TXTfilepath.Location = new System.Drawing.Point(200, 68);
            this.TXTfilepath.Name = "TXTfilepath";
            this.TXTfilepath.Size = new System.Drawing.Size(0, 13);
            this.TXTfilepath.TabIndex = 8;
            // 
            // BTNcopyhash
            // 
            this.BTNcopyhash.Location = new System.Drawing.Point(203, 425);
            this.BTNcopyhash.Name = "BTNcopyhash";
            this.BTNcopyhash.Size = new System.Drawing.Size(437, 23);
            this.BTNcopyhash.TabIndex = 9;
            this.BTNcopyhash.Text = "copy dat shiz";
            this.BTNcopyhash.UseVisualStyleBackColor = true;
            this.BTNcopyhash.Click += new System.EventHandler(this.BTNcopyhash_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTNcopyhash);
            this.Controls.Add(this.TXTfilepath);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.TXTchecksum);
            this.Controls.Add(this.BTNcalculatehash);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CBXhashtype);
            this.Controls.Add(this.BTNopenfiles);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Swag Checsum";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BTNopenfiles;
        private System.Windows.Forms.ComboBox CBXhashtype;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BTNcalculatehash;
        private System.Windows.Forms.TextBox TXTchecksum;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label TXTfilepath;
        private System.Windows.Forms.Button BTNcopyhash;
    }
}

