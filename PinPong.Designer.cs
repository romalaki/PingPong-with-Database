namespace itproger
{
    partial class PinPong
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
            this.components = new System.ComponentModel.Container();
            this.ball = new System.Windows.Forms.PictureBox();
            this.platform = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ball)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.platform)).BeginInit();
            this.SuspendLayout();
            // 
            // ball
            // 
            this.ball.BackColor = System.Drawing.Color.IndianRed;
            this.ball.Location = new System.Drawing.Point(405, 107);
            this.ball.Name = "ball";
            this.ball.Size = new System.Drawing.Size(57, 46);
            this.ball.TabIndex = 0;
            this.ball.TabStop = false;
            // 
            // platform
            // 
            this.platform.BackColor = System.Drawing.SystemColors.Highlight;
            this.platform.Location = new System.Drawing.Point(362, 418);
            this.platform.Name = "platform";
            this.platform.Size = new System.Drawing.Size(301, 30);
            this.platform.TabIndex = 1;
            this.platform.TabStop = false;
            this.platform.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.platform_PreviewKeyDown);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(966, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "0";
            // 
            // PinPong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 460);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.platform);
            this.Controls.Add(this.ball);
            this.Name = "PinPong";
            this.Text = "PinPong";
            this.Load += new System.EventHandler(this.PinPong_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PinPong_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.ball)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.platform)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ball;
        private System.Windows.Forms.PictureBox platform;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
    }
}