namespace DemoSS
{
    partial class AddPartnerForm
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
            textBoxName = new TextBox();
            textBoxDirector = new TextBox();
            textBoxPhone = new TextBox();
            comboBoxType = new ComboBox();
            buttonSave = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ss = new Label();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(144, 48);
            textBoxName.Margin = new Padding(3, 4, 3, 4);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(138, 27);
            textBoxName.TabIndex = 0;
            textBoxName.KeyPress += textBoxName_KeyPress;
            // 
            // textBoxDirector
            // 
            textBoxDirector.Location = new Point(144, 87);
            textBoxDirector.Margin = new Padding(3, 4, 3, 4);
            textBoxDirector.Name = "textBoxDirector";
            textBoxDirector.Size = new Size(138, 27);
            textBoxDirector.TabIndex = 1;
            textBoxDirector.KeyPress += textBoxDirector_KeyPress;
            // 
            // textBoxPhone
            // 
            textBoxPhone.Location = new Point(144, 132);
            textBoxPhone.Margin = new Padding(3, 4, 3, 4);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(138, 27);
            textBoxPhone.TabIndex = 2;
            textBoxPhone.TextChanged += textBoxPhone_TextChanged;
            textBoxPhone.KeyPress += textBoxPhone_KeyPress;
            // 
            // comboBoxType
            // 
            comboBoxType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "ЗАО", "ОАО", "ООО", "АО", "ИП", "ГУП", "МУП", "ПАО" });
            comboBoxType.Location = new Point(144, 12);
            comboBoxType.Margin = new Padding(3, 4, 3, 4);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(138, 28);
            comboBoxType.TabIndex = 3;
            comboBoxType.KeyPress += comboBoxType_KeyPress;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(14, 172);
            buttonSave.Margin = new Padding(3, 4, 3, 4);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(86, 31);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // button2
            // 
            button2.DialogResult = DialogResult.Continue;
            button2.Location = new Point(197, 172);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(86, 31);
            button2.TabIndex = 5;
            button2.Text = "Отмена";
            button2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 52);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 6;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 91);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 7;
            label2.Text = "Директор";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 16);
            label3.Name = "label3";
            label3.Size = new Size(35, 20);
            label3.TabIndex = 8;
            label3.Text = "Тип";
            // 
            // ss
            // 
            ss.AutoSize = true;
            ss.Location = new Point(14, 136);
            ss.Name = "ss";
            ss.Size = new Size(69, 20);
            ss.TabIndex = 9;
            ss.Text = "Телефон";
            // 
            // AddPartnerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(296, 215);
            Controls.Add(ss);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(buttonSave);
            Controls.Add(comboBoxType);
            Controls.Add(textBoxPhone);
            Controls.Add(textBoxDirector);
            Controls.Add(textBoxName);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(3, 4, 3, 4);
            Name = "AddPartnerForm";
            Text = "Добавление партнера";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxName;
        private TextBox textBoxDirector;
        private TextBox textBoxPhone;
        private ComboBox comboBoxType;
        private Button buttonSave;
        private Button button2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label ss;
    }
}