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
Me.openFileDialog1 = New System.Windows.Forms.OpenFileDialog
Me.SftTree1 = New Softelvdm.SftTreeNET.SftTree
CType(Me.SftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'openFileDialog1
'
Me.openFileDialog1.DefaultExt = "*.dll"
Me.openFileDialog1.FileName = "openFileDialog1"
'
'SftTree1
'
Me.SftTree1.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(100, 0, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
Me.SftTree1.Contents = CType(resources.GetObject("SftTree1.Contents"), Softelvdm.SftTreeNET.ContentsClass)
Me.SftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
Me.SftTree1.Location = New System.Drawing.Point(12, 12)
Me.SftTree1.Name = "SftTree1"
Me.SftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
Me.SftTree1.Size = New System.Drawing.Size(139, 222)
Me.SftTree1.TabIndex = 0
'
'Form1
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(163, 246)
Me.Controls.Add(Me.SftTree1)
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Name = "Form1"
Me.Text = "SftTree/NET"
CType(Me.SftTree1, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
CType(Me.SftTree1, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Private WithEvents openFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents SftTree1 As Softelvdm.SftTreeNET.SftTree

End Class
