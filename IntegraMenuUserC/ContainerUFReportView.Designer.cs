namespace IntegraMenuUserC
{
    partial class ContainerUFReportView : System.Windows.Forms.Form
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContainerUFReportView));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tlbPrincipal = new System.Windows.Forms.ToolStrip();
            this.tlbcmdExit = new System.Windows.Forms.ToolStripButton();
            this.tlbPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "add.png");
            this.imageList1.Images.SetKeyName(1, "back.png");
            this.imageList1.Images.SetKeyName(2, "cancel.png");
            this.imageList1.Images.SetKeyName(3, "delete.png");
            this.imageList1.Images.SetKeyName(4, "edit.png");
            this.imageList1.Images.SetKeyName(5, "i.png");
            this.imageList1.Images.SetKeyName(6, "next.png");
            this.imageList1.Images.SetKeyName(7, "play.png");
            this.imageList1.Images.SetKeyName(8, "save.png");
            this.imageList1.Images.SetKeyName(9, "search.png");
            this.imageList1.Images.SetKeyName(10, "settings.png");
            // 
            // tlbPrincipal
            // 
            this.tlbPrincipal.AccessibleRole = System.Windows.Forms.AccessibleRole.Application;
            this.tlbPrincipal.AutoSize = false;
            this.tlbPrincipal.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tlbPrincipal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tlbPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlbcmdExit});
            this.tlbPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.tlbPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlbPrincipal.Name = "tlbPrincipal";
            this.tlbPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.tlbPrincipal.Size = new System.Drawing.Size(1004, 24);
            this.tlbPrincipal.TabIndex = 6;
            this.tlbPrincipal.Text = "toolStrip1";
            this.tlbPrincipal.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.tlbPrincipal_ItemClicked);
            // 
            // tlbcmdExit
            // 
            this.tlbcmdExit.AutoSize = false;
            this.tlbcmdExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdExit.Image = global::IntegraMenuUserC.Properties.Resources.ipod;
            this.tlbcmdExit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdExit.Name = "tlbcmdExit";
            this.tlbcmdExit.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdExit.Text = "Salir";
            // 
            // ContainerUFReportView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1004, 785);
            this.Controls.Add(this.tlbPrincipal);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ContainerUFReportView";
            this.Activated += new System.EventHandler(this.ContainerUFReportView_Activated);
            this.Load += new System.EventHandler(this.ContainerUFReportView_Load);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ContainerUFReportView_MouseMove);
            this.tlbPrincipal.ResumeLayout(false);
            this.tlbPrincipal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStrip tlbPrincipal;
        private System.Windows.Forms.ToolStripButton tlbcmdExit;
    }
}
