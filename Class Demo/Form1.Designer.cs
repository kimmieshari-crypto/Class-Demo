namespace Class_Demo
{
    partial class FormMain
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
        private void InitializeComponent()
        {
            textBoxCampusFeed = new TextBox();
            buttonStartCampusFeed = new Button();
            SuspendLayout();
            // 
            // textBoxCampusFeed
            // 
            textBoxCampusFeed.Location = new Point(128, 12);
            textBoxCampusFeed.Multiline = true;
            textBoxCampusFeed.Name = "textBoxCampusFeed";
            textBoxCampusFeed.Size = new Size(455, 128);
            textBoxCampusFeed.TabIndex = 0;
            // 
            // buttonStartCampusFeed
            // 
            buttonStartCampusFeed.Location = new Point(128, 205);
            buttonStartCampusFeed.Name = "buttonStartCampusFeed";
            buttonStartCampusFeed.Size = new Size(166, 29);
            buttonStartCampusFeed.TabIndex = 1;
            buttonStartCampusFeed.Text = "Start Campus Feed";
            buttonStartCampusFeed.UseVisualStyleBackColor = true;
            buttonStartCampusFeed.Click += buttonStartCampusFeed_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonStartCampusFeed);
            Controls.Add(textBoxCampusFeed);
            Name = "FormMain";
            Text = "UAT Campus";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxCampusFeed;
        private Button buttonStartCampusFeed;
    }
}
