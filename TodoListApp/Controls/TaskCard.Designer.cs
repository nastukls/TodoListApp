namespace TodoListApp.Controls
{
    partial class TaskCard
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
            chkCompleted = new CheckBox();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDueDate = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Location = new Point(-1, 32);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(28, 27);
            chkCompleted.TabIndex = 0;
            chkCompleted.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblTitle.Location = new Point(33, -1);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 35);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Arial", 9F);
            lblDescription.ForeColor = Color.Gray;
            lblDescription.Location = new Point(33, 33);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(77, 27);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Font = new Font("Arial", 8.5F);
            lblDueDate.ForeColor = Color.DarkBlue;
            lblDueDate.Location = new Point(33, 64);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(71, 26);
            lblDueDate.TabIndex = 3;
            lblDueDate.Text = "label1";
            lblDueDate.Click += lblDueDate_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(300, 21);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 46);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(447, 21);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblDueDate);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Controls.Add(chkCompleted);
            Name = "TaskCard";
            Size = new Size(600, 90);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCompleted;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblDueDate;
        private Button btnEdit;
        private Button btnDelete;
    }
}
