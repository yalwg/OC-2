
namespace OC_2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtDir1;
        private TextBox txtDir2;
        private Button btnBrowse1;
        private Button btnBrowse2;
        private Button btnCompare;
        private Label lblResult;
        private Label lblDir1;
        private Label lblDir2;
        private ProgressBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtDir1 = new TextBox();
            txtDir2 = new TextBox();
            btnBrowse1 = new Button();
            btnBrowse2 = new Button();
            btnCompare = new Button();
            lblResult = new Label();
            lblDir1 = new Label();
            lblDir2 = new Label();
            progressBar = new ProgressBar();
            SuspendLayout();
            // 
            // txtDir1
            // 
            txtDir1.Location = new Point(85, 12);
            txtDir1.Name = "txtDir1";
            txtDir1.ReadOnly = true;
            txtDir1.Size = new Size(250, 27);
            txtDir1.TabIndex = 1;
            // 
            // txtDir2
            // 
            txtDir2.Location = new Point(85, 42);
            txtDir2.Name = "txtDir2";
            txtDir2.ReadOnly = true;
            txtDir2.Size = new Size(250, 27);
            txtDir2.TabIndex = 4;
            // 
            // btnBrowse1
            // 
            btnBrowse1.Location = new Point(345, 10);
            btnBrowse1.Name = "btnBrowse1";
            btnBrowse1.Size = new Size(75, 29);
            btnBrowse1.TabIndex = 2;
            btnBrowse1.Text = "Обзор...";
            btnBrowse1.UseVisualStyleBackColor = true;
            // 
            // btnBrowse2
            // 
            btnBrowse2.Location = new Point(345, 40);
            btnBrowse2.Name = "btnBrowse2";
            btnBrowse2.Size = new Size(75, 29);
            btnBrowse2.TabIndex = 5;
            btnBrowse2.Text = "Обзор...";
            btnBrowse2.UseVisualStyleBackColor = true;
            // 
            // btnCompare
            // 
            btnCompare.BackColor = Color.LightBlue;
            btnCompare.Location = new Point(10, 86);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(410, 30);
            btnCompare.TabIndex = 6;
            btnCompare.Text = "Сравнить количество скрытых файлов";
            btnCompare.UseVisualStyleBackColor = false;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.Fixed3D;
            lblResult.Location = new Point(10, 161);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(410, 80);
            lblResult.TabIndex = 8;
            lblResult.Text = "Результат будет отображен здесь...";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDir1
            // 
            lblDir1.AutoSize = true;
            lblDir1.Location = new Point(1, 15);
            lblDir1.Name = "lblDir1";
            lblDir1.Size = new Size(78, 20);
            lblDir1.TabIndex = 0;
            lblDir1.Text = "Каталог 1:";
            // 
            // lblDir2
            // 
            lblDir2.AutoSize = true;
            lblDir2.Location = new Point(1, 45);
            lblDir2.Name = "lblDir2";
            lblDir2.Size = new Size(78, 20);
            lblDir2.TabIndex = 3;
            lblDir2.Text = "Каталог 2:";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(10, 122);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(410, 20);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 7;
            progressBar.Visible = false;
            // 
            // MainForm
            // 
            ClientSize = new Size(434, 278);
            Controls.Add(lblDir1);
            Controls.Add(txtDir1);
            Controls.Add(btnBrowse1);
            Controls.Add(lblDir2);
            Controls.Add(txtDir2);
            Controls.Add(btnBrowse2);
            Controls.Add(btnCompare);
            Controls.Add(progressBar);
            Controls.Add(lblResult);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "lab2";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}