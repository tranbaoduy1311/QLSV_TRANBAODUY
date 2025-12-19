namespace quanly
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Giải phóng tài nguyên
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 653);
            this.Name = "Form1";
            this.Text = "Hệ Thống Quản Lý Trường Học";
            this.ResumeLayout(false);
        }
        #endregion
    }
}