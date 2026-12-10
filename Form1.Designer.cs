namespace GUI20261210
{
    partial class FrmPocketMoney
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
            nudBudget = new NumericUpDown();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            btnAdd = new Button();
            lstExpenses = new ListBox();
            lblCount = new Label();
            lblSpent = new Label();
            lblRemaining = new Label();
            btnNewWeek = new Button();
            btnExit = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblFood = new Label();
            nudAmount = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudBudget).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            SuspendLayout();
            // 
            // nudBudget
            // 
            nudBudget.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudBudget.Location = new Point(139, 42);
            nudBudget.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudBudget.Name = "nudBudget";
            nudBudget.Size = new Size(152, 23);
            nudBudget.TabIndex = 0;
            nudBudget.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // txtName
            // 
            txtName.Location = new Point(139, 84);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "mire költöttél?";
            txtName.Size = new Size(228, 23);
            txtName.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "étel", "közlekedés", "szórakozás", "egyéb" });
            cmbCategory.Location = new Point(139, 182);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(228, 23);
            cmbCategory.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(272, 230);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 34);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Rögzítés";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lstExpenses
            // 
            lstExpenses.FormattingEnabled = true;
            lstExpenses.Location = new Point(28, 287);
            lstExpenses.Name = "lstExpenses";
            lstExpenses.Size = new Size(339, 109);
            lstExpenses.TabIndex = 5;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(72, 464);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(102, 15);
            lblCount.TabIndex = 6;
            lblCount.Text = "Kiadások száma: 0";
            // 
            // lblSpent
            // 
            lblSpent.AutoSize = true;
            lblSpent.Location = new Point(272, 464);
            lblSpent.Name = "lblSpent";
            lblSpent.Size = new Size(73, 15);
            lblSpent.TabIndex = 7;
            lblSpent.Text = "Elköltve: 0 Ft";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Location = new Point(72, 526);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(88, 15);
            lblRemaining.TabIndex = 8;
            lblRemaining.Text = "Maradt: 5000 Ft";
            // 
            // btnNewWeek
            // 
            btnNewWeek.Location = new Point(72, 602);
            btnNewWeek.Name = "btnNewWeek";
            btnNewWeek.Size = new Size(75, 23);
            btnNewWeek.TabIndex = 9;
            btnNewWeek.Text = "Új hét";
            btnNewWeek.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(272, 602);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 10;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 42);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 11;
            label4.Text = "Heti keret (Ft):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 84);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 12;
            label5.Text = "Megnevezés: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(28, 135);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 13;
            label6.Text = "Összeg (Ft): ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(28, 182);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 14;
            label7.Text = "Kategória:";
            // 
            // lblFood
            // 
            lblFood.AutoSize = true;
            lblFood.Location = new Point(272, 526);
            lblFood.Name = "lblFood";
            lblFood.Size = new Size(84, 15);
            lblFood.TabIndex = 15;
            lblFood.Text = "Ebből étel: 0 Ft";
            // 
            // nudAmount
            // 
            nudAmount.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudAmount.Location = new Point(139, 135);
            nudAmount.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            nudAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(120, 23);
            nudAmount.TabIndex = 16;
            nudAmount.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // FrmPocketMoney
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(591, 725);
            Controls.Add(nudAmount);
            Controls.Add(lblFood);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnExit);
            Controls.Add(btnNewWeek);
            Controls.Add(lblRemaining);
            Controls.Add(lblSpent);
            Controls.Add(lblCount);
            Controls.Add(lstExpenses);
            Controls.Add(btnAdd);
            Controls.Add(cmbCategory);
            Controls.Add(txtName);
            Controls.Add(nudBudget);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPocketMoney";
            Text = "FrmPocketMoney ";
            ((System.ComponentModel.ISupportInitialize)nudBudget).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudBudget;

        public NumericUpDown NudAmount { get; private set; }

        private TextBox txtName;
        private NumericUpDown numericUpDown2;
        private TextBox textBox1;
        private ComboBox cmbCategory;
        private Button btnAdd;
        private Button button1;
        private ListBox lstExpenses;
        private Label lblCount;
        private Label lblSpent;
        private Label lblRemaining;
        private Button btnNewWeek;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button2;
        private Button btnExit;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lblFood;
        private NumericUpDown nudAmount;
    }
}
