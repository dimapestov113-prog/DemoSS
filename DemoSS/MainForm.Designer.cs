namespace DemoSS
{
    partial class MainForm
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
            splitContainer1 = new SplitContainer();
            dataGridView1 = new DataGridView();
            flowLayoutPanel1 = new FlowLayoutPanel();
            buttonAddPartner = new Button();
            btnAddPartner = new Button();
            sss = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(3, 2, 3, 2);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(dataGridView1);
            splitContainer1.Panel1.Controls.Add(flowLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(buttonAddPartner);
            splitContainer1.Panel2.Controls.Add(btnAddPartner);
            splitContainer1.Panel2.Controls.Add(sss);
            splitContainer1.Size = new Size(844, 338);
            splitContainer1.SplitterDistance = 289;
            splitContainer1.SplitterWidth = 3;
            splitContainer1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(844, 289);
            dataGridView1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(844, 289);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // buttonAddPartner
            // 
            buttonAddPartner.Location = new Point(287, -1);
            buttonAddPartner.Name = "buttonAddPartner";
            buttonAddPartner.Size = new Size(265, 40);
            buttonAddPartner.TabIndex = 4;
            buttonAddPartner.Text = "Добавить партнера";
            buttonAddPartner.UseVisualStyleBackColor = true;
            buttonAddPartner.Click += buttonAddPartner_Click;
            // 
            // btnAddPartner
            // 
            btnAddPartner.Location = new Point(576, -1);
            btnAddPartner.Margin = new Padding(3, 2, 3, 2);
            btnAddPartner.Name = "btnAddPartner";
            btnAddPartner.Size = new Size(265, 42);
            btnAddPartner.TabIndex = 3;
            btnAddPartner.Text = "История заказов";
            btnAddPartner.UseVisualStyleBackColor = true;
            btnAddPartner.Click += buttonHirtory_Click;
            // 
            // sss
            // 
            sss.Location = new Point(0, -1);
            sss.Margin = new Padding(3, 2, 3, 2);
            sss.Name = "sss";
            sss.Size = new Size(265, 40);
            sss.TabIndex = 0;
            sss.Text = "Партнеры";
            sss.UseVisualStyleBackColor = true;
            sss.Click += buttonPartner_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(844, 338);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "«Мастер пол»";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private DataGridView dataGridView1;
        private Button sss;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnAddPartner;
        private Button buttonAddPartner;
    }
}
