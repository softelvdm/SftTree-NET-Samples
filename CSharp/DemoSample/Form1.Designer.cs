namespace DemoSample {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.sftTree1 = new Softelvdm.SftTreeNET.SftTree();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).BeginInit();
            this.SuspendLayout();
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 1000;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // sftTree1
            // 
            this.sftTree1.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(150, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 1, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 2, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 3, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 4, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 5, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTree1.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTree1.Contents")));
            this.sftTree1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sftTree1.GridHorizontalColor = System.Drawing.SystemColors.ControlDark;
            this.sftTree1.GridVerticalColor = System.Drawing.SystemColors.ControlDark;
            this.sftTree1.Headers.MaxLines = 3;
            this.sftTree1.Headers.Rows = 2;
            this.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTree1.ItemExpandableImage = ((System.Drawing.Image)(resources.GetObject("sftTree1.ItemExpandableImage")));
            this.sftTree1.ItemExpandedImage = ((System.Drawing.Image)(resources.GetObject("sftTree1.ItemExpandedImage")));
            this.sftTree1.ItemLeafImage = ((System.Drawing.Image)(resources.GetObject("sftTree1.ItemLeafImage")));
            this.sftTree1.Location = new System.Drawing.Point(0, 0);
            this.sftTree1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sftTree1.Name = "sftTree1";
            this.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTree1.Size = new System.Drawing.Size(964, 607);
            this.sftTree1.Splitter.Left.Columns = 1;
            this.sftTree1.Splitter.Offset = 200;
            this.sftTree1.Splitter.Visible = true;
            this.sftTree1.TabIndex = 3;
            this.sftTree1.ItemClick += new Softelvdm.SftTreeNET.SftTree.ItemClickEventHandler(this.sftTree1_ItemClick);
            this.sftTree1.ItemExpanded += new Softelvdm.SftTreeNET.SftTree.ItemExpandedEventHandler(this.sftTree1_ItemExpanded);
            this.sftTree1.ItemCollapsed += new Softelvdm.SftTreeNET.SftTree.ItemCollapsedEventHandler(this.sftTree1_ItemCollapsed);
            this.sftTree1.ColumnResized += new Softelvdm.SftTreeNET.SftTree.ColumnResizedEventHandler(this.sftTree1_ColumnResized);
            this.sftTree1.ColumnReordered += new Softelvdm.SftTreeNET.SftTree.ColumnReorderedEventHandler(this.sftTree1_ColumnReordered);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(964, 607);
            this.Controls.Add(this.sftTree1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Softel vdm, Inc.";
            this.Activated += new System.EventHandler(this.Form1_Activated);
            this.Deactivate += new System.EventHandler(this.Form1_Deactivate);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Move += new System.EventHandler(this.Form1_Move);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.Configuration.IPersistComponentSettings)(this.sftTree1)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Timer Timer1;
        private Softelvdm.SftTreeNET.SftTree sftTree1;
    }
}

