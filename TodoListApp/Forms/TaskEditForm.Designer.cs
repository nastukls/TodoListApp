namespace TodoListApp.Forms
{
    partial class TaskEditForm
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
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            chkHasDueDate = new CheckBox();
            dtpDueDate = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(300, 23);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(200, 39);
            txtTitle.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(300, 100);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(200, 80);
            txtDescription.TabIndex = 1;
            // 
            // chkHasDueDate
            // 
            chkHasDueDate.AutoSize = true;
            chkHasDueDate.Location = new Point(76, 217);
            chkHasDueDate.Name = "chkHasDueDate";
            chkHasDueDate.Size = new Size(332, 36);
            chkHasDueDate.TabIndex = 2;
            chkHasDueDate.Text = "Указать срок выполнения";
            chkHasDueDate.UseVisualStyleBackColor = true;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Enabled = false;
            dtpDueDate.Location = new Point(76, 277);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(400, 39);
            dtpDueDate.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(411, 351);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(602, 351);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // TaskEditForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpDueDate);
            Controls.Add(chkHasDueDate);
            Controls.Add(txtDescription);
            Controls.Add(txtTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TaskEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "TaskEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtDescription;
        private CheckBox chkHasDueDate;
        private DateTimePicker dtpDueDate;
        private Button btnSave;
        private Button btnCancel;
    }
}