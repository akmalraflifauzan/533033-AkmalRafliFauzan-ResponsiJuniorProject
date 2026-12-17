namespace DevTracker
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            tbDevName = new TextBox();
            cbProject = new ComboBox();
            cbContract = new ComboBox();
            nudFeatures = new NumericUpDown();
            nudBugs = new NumericUpDown();
            dgvDevelopers = new DataGridView();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nudFeatures).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBugs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevelopers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(19, 380);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(112, 34);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(253, 380);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(469, 380);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(75, 98);
            label1.Name = "label1";
            label1.Size = new Size(166, 25);
            label1.TabIndex = 3;
            label1.Text = "DEVELOPER DATA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(75, 254);
            label2.Name = "label2";
            label2.Size = new Size(198, 25);
            label2.TabIndex = 4;
            label2.Text = "PERFORMANCE DATA";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(75, 140);
            label3.Name = "label3";
            label3.Size = new Size(145, 25);
            label3.TabIndex = 5;
            label3.Text = "Developer Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(75, 178);
            label4.Name = "label4";
            label4.Size = new Size(117, 25);
            label4.TabIndex = 6;
            label4.Text = "Select Project";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(75, 217);
            label5.Name = "label5";
            label5.Size = new Size(132, 25);
            label5.TabIndex = 7;
            label5.Text = "Contract Status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(75, 294);
            label6.Name = "label6";
            label6.Size = new Size(118, 25);
            label6.TabIndex = 8;
            label6.Text = "Feature Done";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(75, 328);
            label7.Name = "label7";
            label7.Size = new Size(96, 25);
            label7.TabIndex = 9;
            label7.Text = "Bug Count";
            // 
            // tbDevName
            // 
            tbDevName.Location = new Point(253, 134);
            tbDevName.Name = "tbDevName";
            tbDevName.Size = new Size(182, 31);
            tbDevName.TabIndex = 10;
            // 
            // cbProject
            // 
            cbProject.FormattingEnabled = true;
            cbProject.Location = new Point(253, 175);
            cbProject.Name = "cbProject";
            cbProject.Size = new Size(182, 33);
            cbProject.TabIndex = 11;
            // 
            // cbContract
            // 
            cbContract.FormattingEnabled = true;
            cbContract.Location = new Point(253, 214);
            cbContract.Name = "cbContract";
            cbContract.Size = new Size(182, 33);
            cbContract.TabIndex = 12;
            // 
            // nudFeatures
            // 
            nudFeatures.Location = new Point(253, 292);
            nudFeatures.Name = "nudFeatures";
            nudFeatures.Size = new Size(180, 31);
            nudFeatures.TabIndex = 13;
            // 
            // nudBugs
            // 
            nudBugs.Location = new Point(253, 329);
            nudBugs.Name = "nudBugs";
            nudBugs.Size = new Size(180, 31);
            nudBugs.TabIndex = 14;
            // 
            // dgvDevelopers
            // 
            dgvDevelopers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevelopers.Location = new Point(19, 466);
            dgvDevelopers.Name = "dgvDevelopers";
            dgvDevelopers.RowHeadersWidth = 62;
            dgvDevelopers.Size = new Size(1024, 238);
            dgvDevelopers.TabIndex = 15;
            dgvDevelopers.CellClick += dgvDevelopers_CellClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(19, 438);
            label8.Name = "label8";
            label8.Size = new Size(242, 25);
            label8.TabIndex = 16;
            label8.Text = "TEAM PERFORMANCE LIST";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(316, 9);
            label9.Name = "label9";
            label9.Size = new Size(133, 25);
            label9.TabIndex = 17;
            label9.Text = "DEV TRACKER";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(227, 34);
            label10.Name = "label10";
            label10.Size = new Size(302, 25);
            label10.TabIndex = 18;
            label10.Text = "Developer Team Performance Tracker";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(19, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 75);
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 721);
            Controls.Add(pictureBox1);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(dgvDevelopers);
            Controls.Add(nudBugs);
            Controls.Add(nudFeatures);
            Controls.Add(cbContract);
            Controls.Add(cbProject);
            Controls.Add(tbDevName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudFeatures).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBugs).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevelopers).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox tbDevName;
        private ComboBox cbProject;
        private ComboBox cbContract;
        private NumericUpDown nudFeatures;
        private NumericUpDown nudBugs;
        private DataGridView dgvDevelopers;
        private Label label8;
        private Label label9;
        private Label label10;
        private PictureBox pictureBox1;
    }
}
