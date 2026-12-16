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
Me.LoadButton = New System.Windows.Forms.Button
Me.CloseButton = New System.Windows.Forms.Button
Me.openFileDialog1 = New System.Windows.Forms.OpenFileDialog
Me.sftTree1 = New Softelvdm.SftTreeNET.SftTree
CType(Me.sftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'LoadButton
'
Me.LoadButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.LoadButton.Location = New System.Drawing.Point(626, 132)
Me.LoadButton.Name = "LoadButton"
Me.LoadButton.Size = New System.Drawing.Size(84, 56)
Me.LoadButton.TabIndex = 5
Me.LoadButton.Text = "Load New Assembly..."
Me.LoadButton.UseVisualStyleBackColor = True
'
'CloseButton
'
Me.CloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
Me.CloseButton.Location = New System.Drawing.Point(626, 13)
Me.CloseButton.Name = "CloseButton"
Me.CloseButton.Size = New System.Drawing.Size(85, 25)
Me.CloseButton.TabIndex = 4
Me.CloseButton.Text = "Close"
Me.CloseButton.UseVisualStyleBackColor = True
'
'openFileDialog1
'
Me.openFileDialog1.DefaultExt = "*.dll"
Me.openFileDialog1.FileName = "openFileDialog1"
'
'sftTree1
'
Me.sftTree1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.sftTree1.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(100, 0, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default]), New Softelvdm.SftTreeNET.ColumnClass(100, 1, True, True, False, 0, 0, False, False, False, False, True, False, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
Me.sftTree1.Contents = CType(resources.GetObject("sftTree1.Contents"), Softelvdm.SftTreeNET.ContentsClass)
Me.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
Me.sftTree1.Location = New System.Drawing.Point(12, 12)
Me.sftTree1.Name = "sftTree1"
Me.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
Me.sftTree1.Size = New System.Drawing.Size(598, 478)
Me.sftTree1.TabIndex = 3
'
'Form1
'
Me.AcceptButton = Me.LoadButton
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.CancelButton = Me.CloseButton
Me.ClientSize = New System.Drawing.Size(722, 502)
Me.Controls.Add(Me.LoadButton)
Me.Controls.Add(Me.CloseButton)
Me.Controls.Add(Me.sftTree1)
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Name = "Form1"
Me.Text = "Softel vdm, Inc. - ExploreAssembly Sample"
CType(Me.sftTree1, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
CType(Me.sftTree1, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Private WithEvents LoadButton As System.Windows.Forms.Button
    Private WithEvents CloseButton As System.Windows.Forms.Button
    Private WithEvents openFileDialog1 As System.Windows.Forms.OpenFileDialog
    Private WithEvents sftTree1 As Softelvdm.SftTreeNET.SftTree

End Class
