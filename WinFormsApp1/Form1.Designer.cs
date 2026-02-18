namespace WinFormsApp1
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
        private void InitializeComponent()
        {
            Upload_btn = new Button();
            OpenFileDialog = new OpenFileDialog();
            showMetaData = new TextBox();
            SuspendLayout();
            // 
            // Upload_btn
            // 
            Upload_btn.Location = new Point(681, 64);
            Upload_btn.Name = "Upload_btn";
            Upload_btn.Size = new Size(94, 29);
            Upload_btn.TabIndex = 0;
            Upload_btn.Text = "Upload";
            Upload_btn.UseVisualStyleBackColor = true;
            Upload_btn.Click += Upload_btn_Click;
            // 
            // OpenFileDialog
            // 
            OpenFileDialog.FileName = "OpenFileDialog";
            // 
            // showMetaData
            // 
            showMetaData.Location = new Point(30, 12);
            showMetaData.Multiline = true;
            showMetaData.Name = "showMetaData";
            showMetaData.Size = new Size(611, 415);
            showMetaData.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(showMetaData);
            Controls.Add(Upload_btn);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Upload_btn;
        private OpenFileDialog OpenFileDialog;
        private TextBox showMetaData;
    }
}
