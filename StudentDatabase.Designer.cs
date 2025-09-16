namespace Assignment4._2
{
    partial class StudentDatabase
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
            dataGridView1 = new DataGridView();
            gpaField = new TextBox();
            studentNameField = new TextBox();
            studentIDField = new TextBox();
            studentIDLabel = new Label();
            studentNameLabel = new Label();
            gpaLabel = new Label();
            addButton = new Button();
            deleteButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(513, 450);
            dataGridView1.TabIndex = 0;
            // 
            // gpaField
            // 
            gpaField.Location = new Point(558, 269);
            gpaField.Name = "gpaField";
            gpaField.Size = new Size(202, 23);
            gpaField.TabIndex = 1;
            // 
            // studentNameField
            // 
            studentNameField.Location = new Point(558, 225);
            studentNameField.Name = "studentNameField";
            studentNameField.Size = new Size(202, 23);
            studentNameField.TabIndex = 2;
            // 
            // studentIDField
            // 
            studentIDField.Location = new Point(558, 181);
            studentIDField.Name = "studentIDField";
            studentIDField.Size = new Size(202, 23);
            studentIDField.TabIndex = 3;
            // 
            // studentIDLabel
            // 
            studentIDLabel.AutoSize = true;
            studentIDLabel.Location = new Point(558, 163);
            studentIDLabel.Name = "studentIDLabel";
            studentIDLabel.Size = new Size(62, 15);
            studentIDLabel.TabIndex = 4;
            studentIDLabel.Text = "Student ID";
            // 
            // studentNameLabel
            // 
            studentNameLabel.AutoSize = true;
            studentNameLabel.Location = new Point(558, 207);
            studentNameLabel.Name = "studentNameLabel";
            studentNameLabel.Size = new Size(83, 15);
            studentNameLabel.TabIndex = 5;
            studentNameLabel.Text = "Student Name";
            // 
            // gpaLabel
            // 
            gpaLabel.AutoSize = true;
            gpaLabel.Location = new Point(558, 251);
            gpaLabel.Name = "gpaLabel";
            gpaLabel.Size = new Size(29, 15);
            gpaLabel.TabIndex = 6;
            gpaLabel.Text = "GPA";
            // 
            // addButton
            // 
            addButton.Location = new Point(570, 323);
            addButton.Name = "addButton";
            addButton.Size = new Size(81, 23);
            addButton.TabIndex = 7;
            addButton.Text = "Add Record";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(657, 323);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(91, 23);
            deleteButton.TabIndex = 8;
            deleteButton.Text = "Delete Record";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // StudentDatabase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(gpaLabel);
            Controls.Add(studentNameLabel);
            Controls.Add(studentIDLabel);
            Controls.Add(studentIDField);
            Controls.Add(studentNameField);
            Controls.Add(gpaField);
            Controls.Add(dataGridView1);
            Name = "StudentDatabase";
            Text = "StudentDatabase";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox gpaField;
        private TextBox studentNameField;
        private TextBox studentIDField;
        private Label studentIDLabel;
        private Label studentNameLabel;
        private Label gpaLabel;
        private Button addButton;
        private Button deleteButton;
    }
}