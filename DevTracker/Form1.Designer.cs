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
            ((System.ComponentModel.ISupportInitialize)nudFeatures).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBugs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevelopers).BeginInit();
            SuspendLayout();
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(22, 323);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(112, 34);
            btnInsert.TabIndex = 0;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(256, 323);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(472, 323);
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
            label1.Location = new Point(78, 41);
            label1.Name = "label1";
            label1.Size = new Size(154, 25);
            label1.TabIndex = 3;
            label1.Text = "DEVELOPER DATA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(78, 197);
            label2.Name = "label2";
            label2.Size = new Size(186, 25);
            label2.TabIndex = 4;
            label2.Text = "PERFORMANCE DATA";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 83);
            label3.Name = "label3";
            label3.Size = new Size(145, 25);
            label3.TabIndex = 5;
            label3.Text = "Developer Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(78, 121);
            label4.Name = "label4";
            label4.Size = new Size(117, 25);
            label4.TabIndex = 6;
            label4.Text = "Select Project";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(78, 160);
            label5.Name = "label5";
            label5.Size = new Size(132, 25);
            label5.TabIndex = 7;
            label5.Text = "Contract Status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(78, 237);
            label6.Name = "label6";
            label6.Size = new Size(118, 25);
            label6.TabIndex = 8;
            label6.Text = "Feature Done";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(78, 271);
            label7.Name = "label7";
            label7.Size = new Size(96, 25);
            label7.TabIndex = 9;
            label7.Text = "Bug Count";
            // 
            // tbDevName
            // 
            tbDevName.Location = new Point(256, 77);
            tbDevName.Name = "tbDevName";
            tbDevName.Size = new Size(182, 31);
            tbDevName.TabIndex = 10;
            // 
            // cbProject
            // 
            cbProject.FormattingEnabled = true;
            cbProject.Location = new Point(256, 118);
            cbProject.Name = "cbProject";
            cbProject.Size = new Size(182, 33);
            cbProject.TabIndex = 11;
            // 
            // cbContract
            // 
            cbContract.FormattingEnabled = true;
            cbContract.Location = new Point(256, 157);
            cbContract.Name = "cbContract";
            cbContract.Size = new Size(182, 33);
            cbContract.TabIndex = 12;
            // 
            // nudFeatures
            // 
            nudFeatures.Location = new Point(256, 235);
            nudFeatures.Name = "nudFeatures";
            nudFeatures.Size = new Size(180, 31);
            nudFeatures.TabIndex = 13;
            // 
            // nudBugs
            // 
            nudBugs.Location = new Point(256, 272);
            nudBugs.Name = "nudBugs";
            nudBugs.Size = new Size(180, 31);
            nudBugs.TabIndex = 14;
            // 
            // dgvDevelopers
            // 
            dgvDevelopers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevelopers.Location = new Point(22, 373);
            dgvDevelopers.Name = "dgvDevelopers";
            dgvDevelopers.RowHeadersWidth = 62;
            dgvDevelopers.Size = new Size(717, 274);
            dgvDevelopers.TabIndex = 15;
            dgvDevelopers.CellClick += dgvDevelopers_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 680);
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
    }
}
