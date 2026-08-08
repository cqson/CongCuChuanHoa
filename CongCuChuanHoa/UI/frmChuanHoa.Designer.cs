namespace CongCuChuanHoa.UI
{
    partial class frmChuanHoa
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
            this.tvRules = new System.Windows.Forms.TreeView();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtGDB = new System.Windows.Forms.TextBox();
            this.btnBrowseGDB = new System.Windows.Forms.Button();
            this.txtExcel = new System.Windows.Forms.TextBox();
            this.btnBrowseExcel = new System.Windows.Forms.Button();
            this.lblProgress = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tvRules
            // 
            this.tvRules.CheckBoxes = true;
            this.tvRules.Location = new System.Drawing.Point(12, 101);
            this.tvRules.Name = "tvRules";
            this.tvRules.Size = new System.Drawing.Size(676, 302);
            this.tvRules.TabIndex = 0;
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(704, 101);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(75, 23);
            this.btnRun.TabIndex = 1;
            this.btnRun.Text = "Thực thi";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(704, 139);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtGDB
            // 
            this.txtGDB.AllowDrop = true;
            this.txtGDB.Location = new System.Drawing.Point(12, 12);
            this.txtGDB.Name = "txtGDB";
            this.txtGDB.Size = new System.Drawing.Size(676, 22);
            this.txtGDB.TabIndex = 3;
            this.txtGDB.DragDrop += new System.Windows.Forms.DragEventHandler(this.TxtGDB_DragDrop);
            this.txtGDB.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox_DragEnter);
            // 
            // btnBrowseGDB
            // 
            this.btnBrowseGDB.Location = new System.Drawing.Point(704, 12);
            this.btnBrowseGDB.Name = "btnBrowseGDB";
            this.btnBrowseGDB.Size = new System.Drawing.Size(96, 23);
            this.btnBrowseGDB.TabIndex = 4;
            this.btnBrowseGDB.Text = "Chọn GDB";
            this.btnBrowseGDB.UseVisualStyleBackColor = true;
            this.btnBrowseGDB.Click += new System.EventHandler(this.btnBrowseGDB_Click);
            // 
            // txtExcel
            // 
            this.txtExcel.AllowDrop = true;
            this.txtExcel.Location = new System.Drawing.Point(12, 50);
            this.txtExcel.Name = "txtExcel";
            this.txtExcel.Size = new System.Drawing.Size(676, 22);
            this.txtExcel.TabIndex = 5;
            this.txtExcel.DragDrop += new System.Windows.Forms.DragEventHandler(this.TxtExcel_DragDrop);
            this.txtExcel.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox_DragEnter);
            // 
            // btnBrowseExcel
            // 
            this.btnBrowseExcel.Location = new System.Drawing.Point(704, 49);
            this.btnBrowseExcel.Name = "btnBrowseExcel";
            this.btnBrowseExcel.Size = new System.Drawing.Size(96, 23);
            this.btnBrowseExcel.TabIndex = 6;
            this.btnBrowseExcel.Text = "Chọn Excel";
            this.btnBrowseExcel.UseVisualStyleBackColor = true;
            this.btnBrowseExcel.Click += new System.EventHandler(this.btnBrowseExcel_Click);
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new System.Drawing.Point(12, 424);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(68, 17);
            this.lblProgress.TabIndex = 7;
            this.lblProgress.Text = "Sẵn sàng";
            // 
            // frmChuanHoa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 450);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.btnBrowseExcel);
            this.Controls.Add(this.txtExcel);
            this.Controls.Add(this.btnBrowseGDB);
            this.Controls.Add(this.txtGDB);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.tvRules);
            this.Name = "frmChuanHoa";
            this.Text = "Công cụ chuẩn hóa không gian";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView tvRules;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtGDB;
        private System.Windows.Forms.Button btnBrowseGDB;
        private System.Windows.Forms.TextBox txtExcel;
        private System.Windows.Forms.Button btnBrowseExcel;
        private System.Windows.Forms.Label lblProgress;
    }
}