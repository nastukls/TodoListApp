namespace TodoListApp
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
            panelTop = new Panel();
            btnAdd = new Button();
            flowTasksPanel = new FlowLayoutPanel();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnAdd);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(800, 60);
            panelTop.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.Location = new Point(285, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(196, 46);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Новая задача";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // flowTasksPanel
            // 
            flowTasksPanel.AutoScroll = true;
            flowTasksPanel.Dock = DockStyle.Fill;
            flowTasksPanel.FlowDirection = FlowDirection.TopDown;
            flowTasksPanel.Location = new Point(0, 60);
            flowTasksPanel.Name = "flowTasksPanel";
            flowTasksPanel.Size = new Size(800, 390);
            flowTasksPanel.TabIndex = 1;
            flowTasksPanel.WrapContents = false;
            flowTasksPanel.Paint += this.flowTasksPanel_Paint;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowTasksPanel);
            Controls.Add(panelTop);
            Name = "MainForm";
            Text = "Form1";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button btnAdd;
        private FlowLayoutPanel flowTasksPanel;
    }
}
