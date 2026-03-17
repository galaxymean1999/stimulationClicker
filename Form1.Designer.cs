namespace stimulationClicker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent() {
			components = new System.ComponentModel.Container();
			timer1 = new System.Windows.Forms.Timer(components);
			b_click = new Button();
			SuspendLayout();
			// 
			// timer1
			// 
			timer1.Enabled = true;
			timer1.Interval = 1;
			timer1.Tick += Update;
			// 
			// b_click
			// 
			b_click.Font = new Font("Segoe UI", 12F);
			b_click.Location = new Point(538, 312);
			b_click.Name = "b_click";
			b_click.Size = new Size(150, 50);
			b_click.TabIndex = 0;
			b_click.Text = "Click me";
			b_click.UseVisualStyleBackColor = true;
			b_click.Click += b_click_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1221, 727);
			Controls.Add(b_click);
			Name = "Form1";
			Text = "Untitled";
			FormClosed += Form1_FormClosed;
			Paint += Draw;
			ResumeLayout(false);
		}

		#endregion

		private System.Windows.Forms.Timer timer1;
		private Button b_click;
	}
}
