namespace DANILKA_RUDIK_DANILAKA
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            buttonadd = new Button();
            buttonDeleted = new Button();
            buttonchange = new Button();
            buttonsave = new Button();
            colTodoId = new DataGridViewTextBoxColumn();
            rowNumber = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Linen;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colTodoId, rowNumber });
            dataGridView1.Location = new Point(12, 21);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(580, 336);
            dataGridView1.TabIndex = 0;
            // 
            // buttonadd
            // 
            buttonadd.BackColor = Color.SandyBrown;
            buttonadd.Location = new Point(615, 109);
            buttonadd.Name = "buttonadd";
            buttonadd.Size = new Size(101, 47);
            buttonadd.TabIndex = 1;
            buttonadd.Text = "ADD";
            buttonadd.UseVisualStyleBackColor = false;
            buttonadd.Click += buttonadd_Click;
            // 
            // buttonDeleted
            // 
            buttonDeleted.BackColor = Color.SandyBrown;
            buttonDeleted.Location = new Point(615, 208);
            buttonDeleted.Name = "buttonDeleted";
            buttonDeleted.Size = new Size(101, 47);
            buttonDeleted.TabIndex = 2;
            buttonDeleted.Text = "Deleted";
            buttonDeleted.UseVisualStyleBackColor = false;
            buttonDeleted.Click += buttonDeleted_Click;
            // 
            // buttonchange
            // 
            buttonchange.BackColor = Color.SandyBrown;
            buttonchange.Location = new Point(615, 310);
            buttonchange.Name = "buttonchange";
            buttonchange.Size = new Size(101, 47);
            buttonchange.TabIndex = 3;
            buttonchange.Text = "Change";
            buttonchange.UseVisualStyleBackColor = false;
            buttonchange.Click += buttonchange_Click;
            // 
            // buttonsave
            // 
            buttonsave.BackColor = Color.SandyBrown;
            buttonsave.Location = new Point(615, 21);
            buttonsave.Name = "buttonsave";
            buttonsave.Size = new Size(101, 47);
            buttonsave.TabIndex = 4;
            buttonsave.Text = "Save";
            buttonsave.UseVisualStyleBackColor = false;
            buttonsave.Click += buttonsave_Click;
            // 
            // colTodoId
            // 
            colTodoId.HeaderText = "№";
            colTodoId.Name = "colTodoId";
            colTodoId.ReadOnly = true;
            colTodoId.Visible = false;
            // 
            // rowNumber
            // 
            rowNumber.HeaderText = "№ ";
            rowNumber.Name = "rowNumber";
            rowNumber.ReadOnly = true;
            rowNumber.Visible = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BurlyWood;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonsave);
            Controls.Add(buttonchange);
            Controls.Add(buttonDeleted);
            Controls.Add(buttonadd);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button buttonadd;
        private Button buttonDeleted;
        private Button buttonchange;
        private Button buttonsave;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colText;
        private DataGridViewTextBoxColumn colCreatedAt;
        private DataGridViewTextBoxColumn colTodoId;
        private DataGridViewTextBoxColumn rowNumber;
    }
}