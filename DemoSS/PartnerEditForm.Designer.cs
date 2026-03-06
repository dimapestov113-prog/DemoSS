namespace DemoSS
{
    partial class PartnerEditForm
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
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            lblTitle = new Label();
            ss = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            comboBoxType = new ComboBox();
            textBoxPhone = new TextBox();
            textBoxDirector = new TextBox();
            textBoxName = new TextBox();
            btnDelete = new Button();
            btnCancel = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnDelete);
            splitContainer1.Panel2.Controls.Add(btnCancel);
            splitContainer1.Panel2.Controls.Add(btnSave);
            splitContainer1.Size = new Size(433, 265);
            splitContainer1.SplitterDistance = 188;
            splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(lblTitle);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(ss);
            splitContainer2.Panel2.Controls.Add(label3);
            splitContainer2.Panel2.Controls.Add(label2);
            splitContainer2.Panel2.Controls.Add(label1);
            splitContainer2.Panel2.Controls.Add(comboBoxType);
            splitContainer2.Panel2.Controls.Add(textBoxPhone);
            splitContainer2.Panel2.Controls.Add(textBoxDirector);
            splitContainer2.Panel2.Controls.Add(textBoxName);
            splitContainer2.Size = new Size(433, 188);
            splitContainer2.SplitterDistance = 25;
            splitContainer2.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(3, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(50, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "label1";
            // 
            // ss
            // 
            ss.AutoSize = true;
            ss.Location = new Point(12, 128);
            ss.Name = "ss";
            ss.Size = new Size(69, 20);
            ss.TabIndex = 17;
            ss.Text = "Телефон";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 8);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 16;
            label3.Text = "Тип";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 83);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 15;
            label2.Text = "Директор";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 44);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 14;
            label1.Text = "Название";
            // 
            // comboBoxType
            // 
            comboBoxType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "ЗАО", "ОАО", "ООО", "АО", "ИП", "ГУП", "МУП", "ПАО" });
            comboBoxType.Location = new Point(142, 4);
            comboBoxType.Margin = new Padding(3, 4, 3, 4);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(279, 28);
            comboBoxType.TabIndex = 13;
            comboBoxType.KeyPress += TextBoxLetters_KeyPress;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(142, 124);
            textBoxPhone.Margin = new Padding(3, 4, 3, 4);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(279, 27);
            textBoxPhone.TabIndex = 12;
            textBoxPhone.TextChanged += TextBoxPhone_TextChanged;
            textBoxPhone.KeyPress += TextBoxPhone_KeyPress;
            // 
            // textBoxDirector
            // 
            textBoxDirector.Location = new Point(142, 79);
            textBoxDirector.Margin = new Padding(3, 4, 3, 4);
            textBoxDirector.Name = "textBoxDirector";
            textBoxDirector.Size = new Size(279, 27);
            textBoxDirector.TabIndex = 11;
            textBoxDirector.KeyPress += TextBoxLetters_KeyPress;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(142, 40);
            textBoxName.Margin = new Padding(3, 4, 3, 4);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(279, 27);
            textBoxName.TabIndex = 10;
            textBoxName.KeyPress += TextBoxLetters_KeyPress;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(305, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 64);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(155, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(125, 64);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(3, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(125, 65);
            btnSave.TabIndex = 0;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // PartnerEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 265);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "PartnerEditForm";
            Text = "Редактирование партнера";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button btnDelete;
        private Button btnCancel;
        private Button btnSave;
        private SplitContainer splitContainer2;
        private Label lblTitle;
        private Label ss;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox comboBoxType;
        private TextBox textBoxPhone;
        private TextBox textBoxDirector;
        private TextBox textBoxName;
    }
}