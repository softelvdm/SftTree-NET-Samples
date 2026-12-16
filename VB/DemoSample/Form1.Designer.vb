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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.sftTree1 = New Softelvdm.SftTreeNET.SftTree()
        CType(Me.sftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'sftTree1
        '
        Me.sftTree1.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(150, 0, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 1, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 2, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 3, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 4, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 5, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
        Me.sftTree1.Contents = CType(resources.GetObject("sftTree1.Contents"), Softelvdm.SftTreeNET.ContentsClass)
        Me.sftTree1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.sftTree1.GridHorizontalColor = System.Drawing.SystemColors.ControlDark
        Me.sftTree1.GridVerticalColor = System.Drawing.SystemColors.ControlDark
        Me.sftTree1.Headers.MaxLines = 3
        Me.sftTree1.Headers.Rows = 2
        Me.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
        Me.sftTree1.ItemExpandableImage = CType(resources.GetObject("sftTree1.ItemExpandableImage"), System.Drawing.Image)
        Me.sftTree1.ItemExpandedImage = CType(resources.GetObject("sftTree1.ItemExpandedImage"), System.Drawing.Image)
        Me.sftTree1.ItemLeafImage = CType(resources.GetObject("sftTree1.ItemLeafImage"), System.Drawing.Image)
        Me.sftTree1.Location = New System.Drawing.Point(0, 0)
        Me.sftTree1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.sftTree1.Name = "sftTree1"
        Me.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
        Me.sftTree1.Size = New System.Drawing.Size(964, 607)
        Me.sftTree1.Splitter.Left.Columns = 1
        Me.sftTree1.Splitter.Offset = 200
        Me.sftTree1.Splitter.Visible = True
        Me.sftTree1.TabIndex = 2
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(964, 607)
        Me.Controls.Add(Me.sftTree1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Form1"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
        Me.Text = "Softel vdm, Inc."
        CType(Me.sftTree1, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
        CType(Me.sftTree1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Private WithEvents sftTree1 As Softelvdm.SftTreeNET.SftTree

End Class
