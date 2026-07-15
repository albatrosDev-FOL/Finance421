namespace IntegraMenuUserC
{
    partial class ContainerUFR : System.Windows.Forms.Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ContainerUFR));
            this.lblTituloControl = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tlbPrincipal = new System.Windows.Forms.ToolStrip();
            this.tlbcmdFirst = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdPrevius = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdNext = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdul = new System.Windows.Forms.ToolStripButton();
            this.tblcmdSearch = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdNew = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdEdit = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdSave = new System.Windows.Forms.ToolStripButton();
            this.tblcmdDeshacer = new System.Windows.Forms.ToolStripButton();
            this.tlbDelete = new System.Windows.Forms.ToolStripButton();
            this.tlbcmdExit = new System.Windows.Forms.ToolStripButton();
            this.tlbPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTituloControl
            // 
            this.lblTituloControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(64)))), ((int)(((byte)(87)))));
            this.lblTituloControl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTituloControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloControl.ForeColor = System.Drawing.Color.White;
            this.lblTituloControl.Location = new System.Drawing.Point(0, 0);
            this.lblTituloControl.Name = "lblTituloControl";
            this.lblTituloControl.Size = new System.Drawing.Size(1004, 40);
            this.lblTituloControl.TabIndex = 5;
            this.lblTituloControl.Text = "ATIG - Finance - Reportes";
            this.lblTituloControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.tlbPrincipal.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.tlbPrincipal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tlbPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tlbcmdFirst,
            this.tlbcmdPrevius,
            this.tlbcmdNext,
            this.tlbcmdul,
            this.tblcmdSearch,
            this.tlbcmdNew,
            this.tlbcmdEdit,
            this.tlbcmdSave,
            this.tblcmdDeshacer,
            this.tlbDelete,
            this.tlbcmdExit});
            this.tlbPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.tlbPrincipal.Location = new System.Drawing.Point(0, 40);
            this.tlbPrincipal.Name = "tlbPrincipal";
            this.tlbPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.tlbPrincipal.Size = new System.Drawing.Size(1004, 32);
            this.tlbPrincipal.TabIndex = 6;
            this.tlbPrincipal.Text = "toolStrip1";
            this.tlbPrincipal.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.tlbPrincipal_ItemClicked);
            // 
            // tlbcmdFirst
            // 
            this.tlbcmdFirst.AutoSize = false;
            this.tlbcmdFirst.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tlbcmdFirst.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdFirst.Enabled = false;
            this.tlbcmdFirst.Image = global::IntegraMenuUserC.Properties.Resources.First;
            this.tlbcmdFirst.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdFirst.Name = "tlbcmdFirst";
            this.tlbcmdFirst.Padding = new System.Windows.Forms.Padding(2);
            this.tlbcmdFirst.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdFirst.Text = "Primero";
            // 
            // tlbcmdPrevius
            // 
            this.tlbcmdPrevius.AutoSize = false;
            this.tlbcmdPrevius.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.tlbcmdPrevius.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdPrevius.Enabled = false;
            this.tlbcmdPrevius.Image = global::IntegraMenuUserC.Properties.Resources.arrow_left;
            this.tlbcmdPrevius.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdPrevius.Name = "tlbcmdPrevius";
            this.tlbcmdPrevius.Padding = new System.Windows.Forms.Padding(2);
            this.tlbcmdPrevius.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdPrevius.Text = "Anterior";
            // 
            // tlbcmdNext
            // 
            this.tlbcmdNext.AutoSize = false;
            this.tlbcmdNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdNext.Enabled = false;
            this.tlbcmdNext.Image = global::IntegraMenuUserC.Properties.Resources.arrow_right;
            this.tlbcmdNext.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdNext.Name = "tlbcmdNext";
            this.tlbcmdNext.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdNext.Text = "Siguiente";
            // 
            // tlbcmdul
            // 
            this.tlbcmdul.AutoSize = false;
            this.tlbcmdul.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdul.Enabled = false;
            this.tlbcmdul.Image = global::IntegraMenuUserC.Properties.Resources.Last;
            this.tlbcmdul.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdul.Name = "tlbcmdul";
            this.tlbcmdul.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdul.Text = "Ultimo";
            // 
            // tblcmdSearch
            // 
            this.tblcmdSearch.AutoSize = false;
            this.tblcmdSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tblcmdSearch.Enabled = false;
            this.tblcmdSearch.Image = global::IntegraMenuUserC.Properties.Resources.search_lense;
            this.tblcmdSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tblcmdSearch.Name = "tblcmdSearch";
            this.tblcmdSearch.Size = new System.Drawing.Size(32, 32);
            this.tblcmdSearch.Text = "Buscar";
            // 
            // tlbcmdNew
            // 
            this.tlbcmdNew.AutoSize = false;
            this.tlbcmdNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdNew.Enabled = false;
            this.tlbcmdNew.Image = global::IntegraMenuUserC.Properties.Resources.document_file;
            this.tlbcmdNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdNew.Name = "tlbcmdNew";
            this.tlbcmdNew.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdNew.Text = "Nuevo";
            // 
            // tlbcmdEdit
            // 
            this.tlbcmdEdit.AutoSize = false;
            this.tlbcmdEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdEdit.Enabled = false;
            this.tlbcmdEdit.Image = global::IntegraMenuUserC.Properties.Resources.pencil_edit;
            this.tlbcmdEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdEdit.Name = "tlbcmdEdit";
            this.tlbcmdEdit.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdEdit.Text = "Editar";
            // 
            // tlbcmdSave
            // 
            this.tlbcmdSave.AutoSize = false;
            this.tlbcmdSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbcmdSave.Enabled = false;
            this.tlbcmdSave.Image = global::IntegraMenuUserC.Properties.Resources.save_as;
            this.tlbcmdSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbcmdSave.Name = "tlbcmdSave";
            this.tlbcmdSave.Size = new System.Drawing.Size(32, 32);
            this.tlbcmdSave.Text = "Guardar";
            // 
            // tblcmdDeshacer
            // 
            this.tblcmdDeshacer.AutoSize = false;
            this.tblcmdDeshacer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tblcmdDeshacer.Enabled = false;
            this.tblcmdDeshacer.Image = global::IntegraMenuUserC.Properties.Resources.undo;
            this.tblcmdDeshacer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tblcmdDeshacer.Name = "tblcmdDeshacer";
            this.tblcmdDeshacer.Size = new System.Drawing.Size(32, 32);
            this.tblcmdDeshacer.Text = "Deshacer";
            // 
            // tlbDelete
            // 
            this.tlbDelete.AutoSize = false;
            this.tlbDelete.CheckOnClick = true;
            this.tlbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tlbDelete.Enabled = false;
            this.tlbDelete.Image = global::IntegraMenuUserC.Properties.Resources.trash_box;
            this.tlbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tlbDelete.Name = "tlbDelete";
            this.tlbDelete.Size = new System.Drawing.Size(32, 32);
            this.tlbDelete.Text = "Borrar";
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
            // ContainerUFR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1004, 785);
            this.Controls.Add(this.tlbPrincipal);
            this.Controls.Add(this.lblTituloControl);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ContainerUFR";
            this.Activated += new System.EventHandler(this.ContainerUFR_Activated);
            this.Load += new System.EventHandler(this.ContainerUFR_Load);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ContainerUFR_MouseMove);
            this.tlbPrincipal.ResumeLayout(false);
            this.tlbPrincipal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStrip tlbPrincipal;
        private System.Windows.Forms.ToolStripButton tlbcmdFirst;
        private System.Windows.Forms.ToolStripButton tlbcmdPrevius;
        private System.Windows.Forms.ToolStripButton tlbcmdNext;
        private System.Windows.Forms.ToolStripButton tlbcmdul;
        private System.Windows.Forms.ToolStripButton tblcmdSearch;
        private System.Windows.Forms.ToolStripButton tlbcmdSave;
        private System.Windows.Forms.ToolStripButton tlbcmdNew;
        private System.Windows.Forms.ToolStripButton tlbcmdEdit;
        private System.Windows.Forms.ToolStripButton tblcmdDeshacer;
        private System.Windows.Forms.ToolStripButton tlbDelete;
        private System.Windows.Forms.ToolStripButton tlbcmdExit;
        internal System.Windows.Forms.Label lblTituloControl;
    }
}
