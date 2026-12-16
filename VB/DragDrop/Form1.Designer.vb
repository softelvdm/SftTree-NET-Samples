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
Me.SftTree2 = New Softelvdm.SftTreeNET.SftTree
Me.SftTree1 = New Softelvdm.SftTreeNET.SftTree
Me.CloseButton = New System.Windows.Forms.Button
CType(Me.SftTree2, System.ComponentModel.ISupportInitialize).BeginInit()
CType(Me.SftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'SftTree2
'
Me.SftTree2.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(100, 0, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
Me.SftTree2.Contents = CType(resources.GetObject("SftTree2.Contents"), Softelvdm.SftTreeNET.ContentsClass)
Me.SftTree2.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
Me.SftTree2.Location = New System.Drawing.Point(285, 12)
Me.SftTree2.Name = "SftTree2"
Me.SftTree2.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
Me.SftTree2.Size = New System.Drawing.Size(258, 479)
Me.SftTree2.TabIndex = 6
'
'SftTree1
'
Me.SftTree1.Columns.Collection.AddRange(New Softelvdm.SftTreeNET.ColumnClass() {New Softelvdm.SftTreeNET.ColumnClass(100, 0, True, True, False, 0, 0, False, False, False, False, True, True, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.[Default])})
Me.SftTree1.Contents = CType(resources.GetObject("SftTree1.Contents"), Softelvdm.SftTreeNET.ContentsClass)
Me.SftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch
Me.SftTree1.Location = New System.Drawing.Point(12, 12)
Me.SftTree1.Name = "SftTree1"
Me.SftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch
Me.SftTree1.Size = New System.Drawing.Size(258, 479)
Me.SftTree1.TabIndex = 5
'
'CloseButton
'
Me.CloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
Me.CloseButton.Location = New System.Drawing.Point(557, 12)
Me.CloseButton.Name = "CloseButton"
Me.CloseButton.Size = New System.Drawing.Size(85, 25)
Me.CloseButton.TabIndex = 4
Me.CloseButton.Text = "Close"
Me.CloseButton.UseVisualStyleBackColor = True
'
'Form1
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
Me.ClientSize = New System.Drawing.Size(655, 502)
Me.Controls.Add(Me.SftTree2)
Me.Controls.Add(Me.SftTree1)
Me.Controls.Add(Me.CloseButton)
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
Me.Name = "Form1"
Me.Text = "Softel vdm, Inc. - DragDrop Sample"
CType(Me.SftTree2, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
CType(Me.SftTree2, System.ComponentModel.ISupportInitialize).EndInit()
CType(Me.SftTree1, System.Configuration.IPersistComponentSettings).LoadComponentSettings()
CType(Me.SftTree1, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Private WithEvents SftTree2 As Softelvdm.SftTreeNET.SftTree
    Private WithEvents SftTree1 As Softelvdm.SftTreeNET.SftTree
    Private WithEvents CloseButton As System.Windows.Forms.Button

End Class
