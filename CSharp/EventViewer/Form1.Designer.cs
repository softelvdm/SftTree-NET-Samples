namespace EventViewer {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.sftTree1 = new Softelvdm.SftTreeNET.SftTree();
            this.sftTreeList = new Softelvdm.SftTreeNET.SftTree();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sftTreeList)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.SystemColors.Control;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.textBox1);
            this.splitContainer1.Panel1.Controls.Add(this.sftTree1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.sftTreeList);
            this.splitContainer1.Size = new System.Drawing.Size(948, 538);
            this.splitContainer1.SplitterDistance = 508;
            this.splitContainer1.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(242, 515);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(124, 20);
            this.textBox1.TabIndex = 2;
            this.textBox1.Visible = false;
            this.textBox1.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.textBox1_PreviewKeyDown);
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
            // 
            // sftTree1
            // 
            this.sftTree1.AllowDrop = true;
            this.sftTree1.AutoExpandDragDrop = true;
            this.sftTree1.AutoExpandHover = true;
            this.sftTree1.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(100, 0, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(150, 1, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 2, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(100, 3, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTree1.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTree1.Contents")));
            this.sftTree1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sftTree1.Headers.AllowMergeFromPreviousDefault = true;
            this.sftTree1.Headers.MergeWithNextDefault = true;
            this.sftTree1.Headers.Rows = 2;
            this.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTree1.ItemExpandableImage = ((System.Drawing.Image)(resources.GetObject("sftTree1.ItemExpandableImage")));
            this.sftTree1.ItemExpandedImage = ((System.Drawing.Image)(resources.GetObject("sftTree1.ItemExpandedImage")));
            this.sftTree1.ItemLeafImage = ((System.Drawing.Image)(resources.GetObject("sftTree1.ItemLeafImage")));
            this.sftTree1.Location = new System.Drawing.Point(0, 0);
            this.sftTree1.Name = "sftTree1";
            this.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTree1.SelectionHighlightStyle = Softelvdm.SftTreeNET.SelectionHighlightStyleEnum.HierarchyCell;
            this.sftTree1.Size = new System.Drawing.Size(508, 538);
            this.sftTree1.SmoothScroll = false;
            this.sftTree1.Splitter.Left.Columns = 2;
            this.sftTree1.Splitter.Offset = 250;
            this.sftTree1.Splitter.Visible = true;
            this.sftTree1.TabIndex = 0;
            this.sftTree1.ColumnReordered += new Softelvdm.SftTreeNET.SftTree.ColumnReorderedEventHandler(this.sftTree1_ColumnReordered);
            this.sftTree1.MouseMoveHoverTimer += new System.EventHandler(this.sftTree1_MouseMoveHoverTimer);
            this.sftTree1.EditAllowed += new Softelvdm.SftTreeNET.SftTree.EditAllowedEventHandler(this.sftTree1_EditAllowed);
            this.sftTree1.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.sftTree1_PreviewKeyDown);
            this.sftTree1.GiveFeedback += new System.Windows.Forms.GiveFeedbackEventHandler(this.sftTree1_GiveFeedback);
            this.sftTree1.QueryContinueDrag += new System.Windows.Forms.QueryContinueDragEventHandler(this.sftTree1_QueryContinueDrag);
            this.sftTree1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftTree1_KeyDown);
            this.sftTree1.MouseLeave += new System.EventHandler(this.sftTree1_MouseLeave);
            this.sftTree1.ShowToolTip += new Softelvdm.SftTreeNET.SftTree.ShowToolTipEventHandler(this.sftTree1_ShowToolTip);
            this.sftTree1.MouseHover += new System.EventHandler(this.sftTree1_MouseHover);
            this.sftTree1.MouseEnter += new System.EventHandler(this.sftTree1_MouseEnter);
            this.sftTree1.Enter += new System.EventHandler(this.sftTree1_Enter);
            this.sftTree1.DragEnter += new System.Windows.Forms.DragEventHandler(this.sftTree1_DragEnter);
            this.sftTree1.HorizontalOffsetChanged += new Softelvdm.SftTreeNET.SftTree.HorizontalOffsetChangedEventHandler(this.sftTree1_HorizontalOffsetChanged);
            this.sftTree1.FooterHeightChanged += new Softelvdm.SftTreeNET.SftTree.FooterHeightChangedEventHandler(this.sftTree1_FooterHeightChanged);
            this.sftTree1.HeaderHeightChanged += new Softelvdm.SftTreeNET.SftTree.HeaderHeightChangedEventHandler(this.sftTree1_HeaderHeightChanged);
            this.sftTree1.FooterDoubleClicked += new Softelvdm.SftTreeNET.SftTree.FooterDoubleClickedEventHandler(this.sftTree1_FooterDoubleClicked);
            this.sftTree1.Leave += new System.EventHandler(this.sftTree1_Leave);
            this.sftTree1.ItemCollapsed += new Softelvdm.SftTreeNET.SftTree.ItemCollapsedEventHandler(this.sftTree1_ItemCollapsed);
            this.sftTree1.DragDrop += new System.Windows.Forms.DragEventHandler(this.sftTree1_DragDrop);
            this.sftTree1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.sftTree1_MouseDoubleClick);
            this.sftTree1.ShowScrollTip += new Softelvdm.SftTreeNET.SftTree.ShowScrollTipEventHandler(this.sftTree1_ShowScrollTip);
            this.sftTree1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.sftTree1_MouseMove);
            this.sftTree1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.sftTree1_MouseClick);
            this.sftTree1.ItemClick += new Softelvdm.SftTreeNET.SftTree.ItemClickEventHandler(this.sftTree1_ItemClick);
            this.sftTree1.FocusObjectChanged += new Softelvdm.SftTreeNET.SftTree.FocusObjectChangedEventHandler(this.sftTree1_FocusObjectChanged);
            this.sftTree1.MouseMoveTimer += new System.EventHandler(this.sftTree1_MouseMoveTimer);
            this.sftTree1.FooterClicked += new Softelvdm.SftTreeNET.SftTree.FooterClickedEventHandler(this.sftTree1_FooterClicked);
            this.sftTree1.SelectionChanged += new Softelvdm.SftTreeNET.SftTree.SelectionChangedEventHandler(this.sftTree1_SelectionChanged);
            this.sftTree1.DragLeave += new System.EventHandler(this.sftTree1_DragLeave);
            this.sftTree1.EditSetup += new Softelvdm.SftTreeNET.SftTree.EditSetupEventHandler(this.sftTree1_EditSetup);
            this.sftTree1.RadioButtonClicked += new Softelvdm.SftTreeNET.SftTree.RadioButtonEventHandler(this.sftTree1_RadioButtonClicked);
            this.sftTree1.EditClickOutside += new Softelvdm.SftTreeNET.SftTree.EditClickOutsideEventHandler(this.sftTree1_EditClickOutside);
            this.sftTree1.ItemExpanded += new Softelvdm.SftTreeNET.SftTree.ItemExpandedEventHandler(this.sftTree1_ItemExpanded);
            this.sftTree1.ColumnResized += new Softelvdm.SftTreeNET.SftTree.ColumnResizedEventHandler(this.sftTree1_ColumnResized);
            this.sftTree1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.sftTree1_KeyPress);
            this.sftTree1.TopItemChanged += new Softelvdm.SftTreeNET.SftTree.TopItemChangedEventHandler(this.sftTree1_TopItemChanged);
            this.sftTree1.HeaderDoubleClicked += new Softelvdm.SftTreeNET.SftTree.HeaderDoubleClickedEventHandler(this.sftTree1_HeaderDoubleClicked);
            this.sftTree1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sftTree1_MouseDown);
            this.sftTree1.CheckBoxClicked += new Softelvdm.SftTreeNET.SftTree.CheckBoxEventHandler(this.sftTree1_CheckBoxClicked);
            this.sftTree1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.sftTree1_KeyUp);
            this.sftTree1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.sftTree1_MouseUp);
            this.sftTree1.DragDetected += new Softelvdm.SftTreeNET.SftTree.DragDetectedEventHandler(this.sftTree1_DragDetected);
            this.sftTree1.ItemRemoved += new Softelvdm.SftTreeNET.SftTree.ItemRemovedEventHandler(this.sftTree1_ItemRemoved);
            this.sftTree1.EditEnded += new Softelvdm.SftTreeNET.SftTree.EditEndedEventHandler(this.sftTree1_EditEnded);
            this.sftTree1.DragOver += new System.Windows.Forms.DragEventHandler(this.sftTree1_DragOver);
            this.sftTree1.ItemDoubleClick += new Softelvdm.SftTreeNET.SftTree.ItemDoubleClickEventHandler(this.sftTree1_ItemDoubleClick);
            this.sftTree1.EditValidate += new Softelvdm.SftTreeNET.SftTree.EditValidateEventHandler(this.sftTree1_EditValidate);
            this.sftTree1.SplitterOffsetChanged += new Softelvdm.SftTreeNET.SftTree.SplitterOffsetChangedEventHandler(this.sftTree1_SplitterOffsetChanged);
            this.sftTree1.ItemReleased += new Softelvdm.SftTreeNET.SftTree.ItemReleasedEventHandler(this.sftTree1_ItemReleased);
            this.sftTree1.HeaderClicked += new Softelvdm.SftTreeNET.SftTree.HeaderClickedEventHandler(this.sftTree1_HeaderClicked);
            // 
            // sftTreeList
            // 
            this.sftTreeList.BackColor = System.Drawing.Color.Transparent;
            this.sftTreeList.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(130, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default),
            new Softelvdm.SftTreeNET.ColumnClass(130, 1, true, true, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTreeList.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTreeList.Contents")));
            this.sftTreeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sftTreeList.Headers.Reorderable = false;
            this.sftTreeList.Headers.Rows = 2;
            this.sftTreeList.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTreeList.Location = new System.Drawing.Point(0, 0);
            this.sftTreeList.Name = "sftTreeList";
            this.sftTreeList.RowHeaders.Width = 0;
            this.sftTreeList.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTreeList.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            this.sftTreeList.ShowFocusRectangle = false;
            this.sftTreeList.Size = new System.Drawing.Size(436, 538);
            this.sftTreeList.SmoothScroll = false;
            this.sftTreeList.TabIndex = 0;
            this.sftTreeList.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(948, 538);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "EventViewer - Softel vdm, Inc.";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            ((System.Configuration.IPersistComponentSettings)(this.sftTree1)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).EndInit();
            ((System.Configuration.IPersistComponentSettings)(this.sftTreeList)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTreeList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private Softelvdm.SftTreeNET.SftTree sftTree1;
        private Softelvdm.SftTreeNET.SftTree sftTreeList;
        private System.Windows.Forms.TextBox textBox1;

    }
}

