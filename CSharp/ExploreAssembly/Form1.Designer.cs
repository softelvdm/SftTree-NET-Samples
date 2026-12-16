namespace ExploreAssembly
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
            this.sftTree1 = new Softelvdm.SftTreeNET.SftTree();
            this.CloseButton = new System.Windows.Forms.Button();
            this.LoadButton = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).BeginInit();
            this.SuspendLayout();
            // 
            // sftTree1
            // 
            this.sftTree1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.sftTree1.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(100, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 1, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTree1.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTree1.Contents")));
            this.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTree1.Location = new System.Drawing.Point(12, 12);
            this.sftTree1.Name = "sftTree1";
            this.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTree1.Size = new System.Drawing.Size(598, 478);
            this.sftTree1.TabIndex = 0;
            this.sftTree1.Click += new System.EventHandler(this.sftTree1_Click);
            this.sftTree1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftTree1_KeyDown);
            this.sftTree1.ItemClick += new Softelvdm.SftTreeNET.SftTree.ItemClickEventHandler(this.sftTree1_ItemClick);
            this.sftTree1.ItemDoubleClick += new Softelvdm.SftTreeNET.SftTree.ItemDoubleClickEventHandler(this.sftTree1_ItemDoubleClick);
            // 
            // CloseButton
            // 
            this.CloseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseButton.Location = new System.Drawing.Point(626, 13);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(85, 25);
            this.CloseButton.TabIndex = 1;
            this.CloseButton.Text = "Close";
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // LoadButton
            // 
            this.LoadButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LoadButton.Location = new System.Drawing.Point(626, 132);
            this.LoadButton.Name = "LoadButton";
            this.LoadButton.Size = new System.Drawing.Size(84, 56);
            this.LoadButton.TabIndex = 2;
            this.LoadButton.Text = "Load New Assembly...";
            this.LoadButton.UseVisualStyleBackColor = true;
            this.LoadButton.Click += new System.EventHandler(this.LoadButton_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.DefaultExt = "*.dll";
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // Form1
            // 
            this.AcceptButton = this.LoadButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CloseButton;
            this.ClientSize = new System.Drawing.Size(722, 502);
            this.Controls.Add(this.LoadButton);
            this.Controls.Add(this.CloseButton);
            this.Controls.Add(this.sftTree1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(400, 300);
            this.Name = "Form1";
            this.Text = "Softel vdm, Inc. - ExploreAssembly Sample";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.Configuration.IPersistComponentSettings)(this.sftTree1)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Softelvdm.SftTreeNET.SftTree sftTree1;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button LoadButton;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

    }
}

