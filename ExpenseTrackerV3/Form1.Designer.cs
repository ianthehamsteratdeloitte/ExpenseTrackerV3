namespace ExpenseTrackerV3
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
            textBoxAmount = new TextBox();
            comboBoxCategory = new ComboBox();
            dateTimePickerExpense = new DateTimePicker();
            buttonAdd = new Button();
            dataGridViewExpenses = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewExpenses).BeginInit();
            SuspendLayout();
            // 
            // textBoxAmount
            // 
            textBoxAmount.Location = new Point(74, 30);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(150, 31);
            textBoxAmount.TabIndex = 0;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "Food", "Rent", "Transport", "Cat" });
            comboBoxCategory.Location = new Point(304, 30);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(182, 33);
            comboBoxCategory.TabIndex = 1;
            // 
            // dateTimePickerExpense
            // 
            dateTimePickerExpense.Location = new Point(547, 32);
            dateTimePickerExpense.Name = "dateTimePickerExpense";
            dateTimePickerExpense.Size = new Size(300, 31);
            dateTimePickerExpense.TabIndex = 2;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(948, 32);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(112, 34);
            buttonAdd.TabIndex = 3;
            buttonAdd.Text = "Add Expense";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // dataGridViewExpenses
            // 
            dataGridViewExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewExpenses.Location = new Point(597, 220);
            dataGridViewExpenses.Name = "dataGridViewExpenses";
            dataGridViewExpenses.RowHeadersWidth = 62;
            dataGridViewExpenses.Size = new Size(539, 453);
            dataGridViewExpenses.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 800);
            Controls.Add(dataGridViewExpenses);
            Controls.Add(buttonAdd);
            Controls.Add(dateTimePickerExpense);
            Controls.Add(comboBoxCategory);
            Controls.Add(textBoxAmount);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxAmount;
        private ComboBox comboBoxCategory;
        private DateTimePicker dateTimePickerExpense;
        private Button buttonAdd;
        private DataGridView dataGridViewExpenses;
    }
}
