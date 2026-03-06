namespace DemoSS
{
    partial class PartnerCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblRating = new Label();
            lblPhone = new Label();
            lblDirector = new Label();
            lblPercent = new Label();
            lblTitle = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblRating);
            panel1.Controls.Add(lblPhone);
            panel1.Controls.Add(lblDirector);
            panel1.Controls.Add(lblPercent);
            panel1.Controls.Add(lblTitle);
            panel1.Cursor = Cursors.Hand;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(402, 91);
            panel1.TabIndex = 0;
            panel1.Click += PartnerCard_Click;
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(3, 65);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(50, 20);
            lblRating.TabIndex = 9;
            lblRating.Text = "label5";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(3, 45);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(50, 20);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "label4";
            // 
            // lblDirector
            // 
            lblDirector.AutoSize = true;
            lblDirector.Location = new Point(3, 25);
            lblDirector.Name = "lblDirector";
            lblDirector.Size = new Size(50, 20);
            lblDirector.TabIndex = 7;
            lblDirector.Text = "label3";
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.Location = new Point(348, 5);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(50, 20);
            lblPercent.TabIndex = 6;
            lblPercent.Text = "label2";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(3, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(50, 20);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "label1";
            // 
            // PartnerCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "PartnerCard";
            Size = new Size(402, 91);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblRating;
        private Label lblPhone;
        private Label lblDirector;
        private Label lblPercent;
        private Label lblTitle;
    }
}
