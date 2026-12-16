namespace DragDrop
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.CloseButton = new System.Windows.Forms.Button();
            this.sftTree1 = new Softelvdm.SftTreeNET.SftTree();
            this.sftTree2 = new Softelvdm.SftTreeNET.SftTree();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree2)).BeginInit();
            this.SuspendLayout();
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Location = new System.Drawing.Point(558, 11);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(85, 25);
            this.CloseButton.TabIndex = 1;
            this.CloseButton.Text = "Close";
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // sftTree1
            // 
            this.sftTree1.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(100, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTree1.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTree1.Contents")));
            this.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTree1.Location = new System.Drawing.Point(13, 11);
            this.sftTree1.Name = "sftTree1";
            this.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTree1.Size = new System.Drawing.Size(258, 479);
            this.sftTree1.TabIndex = 2;
            this.sftTree1.DragDrop += new System.Windows.Forms.DragEventHandler(this.sftTree1_DragDrop);
            this.sftTree1.DragDetected += new Softelvdm.SftTreeNET.SftTree.DragDetectedEventHandler(this.sftTree1_DragDetected);
            this.sftTree1.DragOver += new System.Windows.Forms.DragEventHandler(this.sftTree1_DragOver);
            // 
            // sftTree2
            // 
            this.sftTree2.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(100, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTree2.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTree2.Contents")));
            this.sftTree2.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTree2.Location = new System.Drawing.Point(286, 11);
            this.sftTree2.Name = "sftTree2";
            this.sftTree2.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTree2.Size = new System.Drawing.Size(258, 479);
            this.sftTree2.TabIndex = 3;
            this.sftTree2.DragDrop += new System.Windows.Forms.DragEventHandler(this.sftTree2_DragDrop);
            this.sftTree2.DragDetected += new Softelvdm.SftTreeNET.SftTree.DragDetectedEventHandler(this.sftTree2_DragDetected);
            this.sftTree2.DragOver += new System.Windows.Forms.DragEventHandler(this.sftTree2_DragOver);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(655, 502);
            this.Controls.Add(this.sftTree2);
            this.Controls.Add(this.sftTree1);
            this.Controls.Add(this.CloseButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(400, 300);
            this.Name = "Form1";
            this.Text = "Softel vdm, Inc. - DragDrop Sample";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.Configuration.IPersistComponentSettings)(this.sftTree1)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).EndInit();
            ((System.Configuration.IPersistComponentSettings)(this.sftTree2)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button CloseButton;
        private Softelvdm.SftTreeNET.SftTree sftTree1;
        private Softelvdm.SftTreeNET.SftTree sftTree2;

    }
}

