namespace IntegraMenuUserC
{
    partial class uscContainerUCR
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(uscContainerUCR));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lblTituloControl = new IntegraMenuUserC.uscLabel();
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
            // lblTituloControl
            // 
            this.lblTituloControl.AutoSize = true;
            this.lblTituloControl.BackColor = System.Drawing.Color.LightSkyBlue;
            this.lblTituloControl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTituloControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloControl.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTituloControl.Location = new System.Drawing.Point(0, 0);
            this.lblTituloControl.Name = "lblTituloControl";
            this.lblTituloControl.Size = new System.Drawing.Size(49, 18);
            this.lblTituloControl.TabIndex = 6;
            this.lblTituloControl.Text = "Titulo";
            this.lblTituloControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uscContainerUCR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.lblTituloControl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.Name = "uscContainerUCR";
            this.Size = new System.Drawing.Size(546, 175);
            this.Load += new System.EventHandler(this.ucIntegraBase_Load);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.uscContainerUCR_MouseMove);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ImageList imageList1;
        internal uscLabel lblTituloControl;
    }
}
