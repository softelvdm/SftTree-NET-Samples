namespace XMLProps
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
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).BeginInit();
            this.SuspendLayout();
            // 
            // sftTree1
            // 
            this.sftTree1.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] {
            new Softelvdm.SftTreeNET.ColumnClass(100, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default)});
            this.sftTree1.Contents = ((Softelvdm.SftTreeNET.ContentsClass)(resources.GetObject("sftTree1.Contents")));
            this.sftTree1.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            this.sftTree1.Location = new System.Drawing.Point(12, 12);
            this.sftTree1.Name = "sftTree1";
            this.sftTree1.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            this.sftTree1.Size = new System.Drawing.Size(141, 222);
            this.sftTree1.TabIndex = 2;
            this.sftTree1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.sftTree1_KeyDown);
            this.sftTree1.RadioButtonClicked += new Softelvdm.SftTreeNET.SftTree.RadioButtonEventHandler(this.sftTree1_RadioButtonClicked);
            this.sftTree1.CheckBoxClicked += new Softelvdm.SftTreeNET.SftTree.CheckBoxEventHandler(this.sftTree1_CheckBoxClicked);
            this.sftTree1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.sftTree1_KeyPress);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(163, 246);
            this.Controls.Add(this.sftTree1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "XML Sample";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.Configuration.IPersistComponentSettings)(this.sftTree1)).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)(this.sftTree1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Softelvdm.SftTreeNET.SftTree sftTree1;
    }
}

