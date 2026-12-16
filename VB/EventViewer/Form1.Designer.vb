<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
Me.SftTree1 = New Softelvdm.SftTreeNET.SftTree
Me.SftTreeList = New Softelvdm.SftTreeNET.SftTree
Me.SplitContainer1 = New System.Windows.Forms.SplitContainer
Me.TextBox1 = New System.Windows.Forms.TextBox
CType(Me.SftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.SftTreeList, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SplitContainer1.Panel1.SuspendLayout()
Me.SplitContainer1.Panel2.SuspendLayout()
Me.SplitContainer1.SuspendLayout()
Me.SuspendLayout()
'
'SftTree1
'
Me.SftTree1.AllowDrop = True
Me.SftTree1.AutoExpandDragDrop = True
Me.SftTree1.AutoExpandHover = True
Me.SftTree1.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(100, 0, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(150, 1, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 2, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 3, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
Me.SftTree1.Contents = CType(resources.GetObject("SftTree1.Contents"), Softelvdm.SftTreeNET.ContentsClass)
Me.SftTree1.Dock = System.Windows.Forms.DockStyle.Fill
Me.SftTree1.Headers.AllowMergeFromPreviousDefault = True
Me.SftTree1.Headers.MergeWithNextDefault = True
Me.SftTree1.Headers.Rows = 2
Me.SftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
Me.SftTree1.ItemExpandableImage = CType(resources.GetObject("SftTree1.ItemExpandableImage"), System.Drawing.Image)
Me.SftTree1.ItemExpandedImage = CType(resources.GetObject("SftTree1.ItemExpandedImage"), System.Drawing.Image)
Me.SftTree1.ItemLeafImage = CType(resources.GetObject("SftTree1.ItemLeafImage"), System.Drawing.Image)
Me.SftTree1.Location = New System.Drawing.Point(0, 0)
Me.SftTree1.Name = "SftTree1"
Me.SftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
Me.SftTree1.SelectionHighlightStyle = Softelvdm.SftTreeNET.SelectionHighlightStyleEnum.HierarchyCell
Me.SftTree1.Size = New System.Drawing.Size(508, 538)
Me.SftTree1.SmoothScroll = False
Me.SftTree1.Splitter.Left.Columns = 2
Me.SftTree1.Splitter.Offset = 250
Me.SftTree1.Splitter.Visible = True
Me.SftTree1.TabIndex = 0
'
'SftTreeList
'
Me.SftTreeList.BackColor = System.Drawing.Color.Transparent
Me.SftTreeList.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(130, 0, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(130, 1, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
Me.SftTreeList.Contents = CType(resources.GetObject("SftTreeList.Contents"), Softelvdm.SftTreeNET.ContentsClass)
Me.SftTreeList.Dock = System.Windows.Forms.DockStyle.Fill
Me.SftTreeList.Headers.Reorderable = False
Me.SftTreeList.Headers.Rows = 2
Me.SftTreeList.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
Me.SftTreeList.Location = New System.Drawing.Point(0, 0)
Me.SftTreeList.Name = "SftTreeList"
Me.SftTreeList.RowHeaders.Width = 0
Me.SftTreeList.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
Me.SftTreeList.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None
Me.SftTreeList.ShowFocusRectangle = False
Me.SftTreeList.Size = New System.Drawing.Size(436, 538)
Me.SftTreeList.SmoothScroll = False
Me.SftTreeList.TabIndex = 0
Me.SftTreeList.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None
'
'SplitContainer1
'
Me.SplitContainer1.BackColor = System.Drawing.SystemColors.Control
Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
Me.SplitContainer1.Name = "SplitContainer1"
'
'SplitContainer1.Panel1
'
Me.SplitContainer1.Panel1.Controls.Add(Me.TextBox1)
Me.SplitContainer1.Panel1.Controls.Add(Me.SftTree1)
'
'SplitContainer1.Panel2
'
Me.SplitContainer1.Panel2.Controls.Add(Me.SftTreeList)
Me.SplitContainer1.Size = New System.Drawing.Size(948, 538)
Me.SplitContainer1.SplitterDistance = 508
Me.SplitContainer1.TabIndex = 1
'
'TextBox1
'
Me.TextBox1.Enabled = False
Me.TextBox1.Location = New System.Drawing.Point(242, 515)
Me.TextBox1.Name = "TextBox1"
Me.TextBox1.Size = New System.Drawing.Size(124, 20)
Me.TextBox1.TabIndex = 2
Me.TextBox1.Visible = False
'
'Form1
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(948, 538)
Me.Controls.Add(Me.SplitContainer1)
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Name = "Form1"
Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
Me.Text = "EventViewer - Softel vdm, Inc."
CType(Me.SftTree1, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
CType(Me.SftTree1, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.SftTreeList, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
CType(Me.SftTreeList, System.ComponentModel.ISupportInitialize).EndInit()
Me.SplitContainer1.Panel1.ResumeLayout(False)
Me.SplitContainer1.Panel1.PerformLayout()
Me.SplitContainer1.Panel2.ResumeLayout(False)
Me.SplitContainer1.ResumeLayout(False)
Me.ResumeLayout(False)

End Sub
    Private WithEvents SftTree1 As Softelvdm.SftTreeNET.SftTree
    Private WithEvents SftTreeList As Softelvdm.SftTreeNET.SftTree
    Private WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Private WithEvents TextBox1 As System.Windows.Forms.TextBox

End Class
