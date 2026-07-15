namespace IntegraMenuUserC
{
    partial class ucIntegraBase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucIntegraBase));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tlbPrincipal = new System.Windows.Forms.ToolStrip();
            this.FirstButton = new System.Windows.Forms.ToolStripMenuItem();
            this.PreviousButton = new System.Windows.Forms.ToolStripMenuItem();
            this.NextButton = new System.Windows.Forms.ToolStripMenuItem();
            this.LastButton = new System.Windows.Forms.ToolStripMenuItem();
            this.SearchButton = new System.Windows.Forms.ToolStripMenuItem();
            this.NewButton = new System.Windows.Forms.ToolStripMenuItem();
            this.EditButton = new System.Windows.Forms.ToolStripMenuItem();
            this.SaveButton = new System.Windows.Forms.ToolStripMenuItem();
            this.UndoButton = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteButton = new System.Windows.Forms.ToolStripMenuItem();
            this.CloseButton = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlIntegraTitulo = new System.Windows.Forms.Panel();
            this.pnlIntegraTittle = new System.Windows.Forms.Panel();
            this.lblTituloControl = new System.Windows.Forms.Label();
            this.pnlIntegraPrincipal = new System.Windows.Forms.Panel();
            this.tlbPrincipal.SuspendLayout();
            this.pnlIntegraTitulo.SuspendLayout();
            this.pnlIntegraTittle.SuspendLayout();
            this.pnlIntegraPrincipal.SuspendLayout();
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
            this.tlbPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(97)))), ((int)(((byte)(112)))), ((int)(((byte)(128)))));
            this.tlbPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlbPrincipal.ImageScalingSize = new System.Drawing.Size(25, 25);
            this.tlbPrincipal.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tlbPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FirstButton,
            this.PreviousButton,
            this.NextButton,
            this.LastButton,
            this.SearchButton,
            this.NewButton,
            this.EditButton,
            this.SaveButton,
            this.UndoButton,
            this.DeleteButton,
            this.CloseButton});
            this.tlbPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.tlbPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlbPrincipal.Name = "tlbPrincipal";
            this.tlbPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.tlbPrincipal.Size = new System.Drawing.Size(1895, 27);
            this.tlbPrincipal.TabIndex = 6;
            this.tlbPrincipal.Text = "toolStrip1";
            this.tlbPrincipal.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.tlbPrincipal_ItemClicked);
            // 
            // FirstButton
            // 
            this.FirstButton.AutoSize = false;
            this.FirstButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.FirstButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.FirstButton.Image = global::IntegraMenuUserC.Properties.Resources.First;
            this.FirstButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.FirstButton.Name = "FirstButton";
            this.FirstButton.Padding = new System.Windows.Forms.Padding(2);
            this.FirstButton.Size = new System.Drawing.Size(25, 25);
            this.FirstButton.Tag = "FirstButton";
            this.FirstButton.Text = "Primero";
            // 
            // PreviousButton
            // 
            this.PreviousButton.AutoSize = false;
            this.PreviousButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PreviousButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.PreviousButton.Image = global::IntegraMenuUserC.Properties.Resources.arrow_left;
            this.PreviousButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.PreviousButton.Name = "PreviousButton";
            this.PreviousButton.Padding = new System.Windows.Forms.Padding(2);
            this.PreviousButton.Size = new System.Drawing.Size(25, 25);
            this.PreviousButton.Tag = "PreviousButton";
            this.PreviousButton.Text = "Anterior";
            // 
            // NextButton
            // 
            this.NextButton.AutoSize = false;
            this.NextButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NextButton.Image = global::IntegraMenuUserC.Properties.Resources.arrow_right;
            this.NextButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NextButton.Name = "NextButton";
            this.NextButton.Size = new System.Drawing.Size(25, 25);
            this.NextButton.Tag = "NextButton";
            this.NextButton.Text = "Siguiente";
            // 
            // LastButton
            // 
            this.LastButton.AutoSize = false;
            this.LastButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.LastButton.Image = global::IntegraMenuUserC.Properties.Resources.Last;
            this.LastButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.LastButton.Name = "LastButton";
            this.LastButton.Size = new System.Drawing.Size(25, 25);
            this.LastButton.Tag = "LastButton";
            this.LastButton.Text = "Ultimo";
            // 
            // SearchButton
            // 
            this.SearchButton.AutoSize = false;
            this.SearchButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SearchButton.Image = global::IntegraMenuUserC.Properties.Resources.search_lense;
            this.SearchButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(25, 25);
            this.SearchButton.Tag = "SearchButton";
            this.SearchButton.Text = "Buscar";
            // 
            // NewButton
            // 
            this.NewButton.AutoSize = false;
            this.NewButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NewButton.Image = global::IntegraMenuUserC.Properties.Resources.document_file;
            this.NewButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NewButton.Name = "NewButton";
            this.NewButton.Size = new System.Drawing.Size(25, 25);
            this.NewButton.Tag = "NewButton";
            this.NewButton.Text = "Nuevo";
            // 
            // EditButton
            // 
            this.EditButton.AutoSize = false;
            this.EditButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.EditButton.Image = global::IntegraMenuUserC.Properties.Resources.pencil_edit;
            this.EditButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.EditButton.Name = "EditButton";
            this.EditButton.Size = new System.Drawing.Size(25, 25);
            this.EditButton.Tag = "EditButton";
            this.EditButton.Text = "Editar";
            // 
            // SaveButton
            // 
            this.SaveButton.AutoSize = false;
            this.SaveButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SaveButton.Image = global::IntegraMenuUserC.Properties.Resources.save_as;
            this.SaveButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(25, 25);
            this.SaveButton.Tag = "SaveButton";
            this.SaveButton.Text = "Guardar";
            // 
            // UndoButton
            // 
            this.UndoButton.AutoSize = false;
            this.UndoButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.UndoButton.Image = global::IntegraMenuUserC.Properties.Resources.undo;
            this.UndoButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.UndoButton.Name = "UndoButton";
            this.UndoButton.Size = new System.Drawing.Size(25, 25);
            this.UndoButton.Tag = "UndoButton";
            this.UndoButton.Text = "Deshacer";
            // 
            // DeleteButton
            // 
            this.DeleteButton.AutoSize = false;
            this.DeleteButton.CheckOnClick = true;
            this.DeleteButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.DeleteButton.Image = global::IntegraMenuUserC.Properties.Resources.trash_box;
            this.DeleteButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(25, 25);
            this.DeleteButton.Tag = "DeleteButton";
            this.DeleteButton.Text = "Borrar";
            // 
            // CloseButton
            // 
            this.CloseButton.AutoSize = false;
            this.CloseButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.CloseButton.Image = global::IntegraMenuUserC.Properties.Resources.ipod;
            this.CloseButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(25, 25);
            this.CloseButton.Tag = "CloseButton";
            this.CloseButton.Text = "Salir";
            // 
            // pnlIntegraTitulo
            // 
            this.pnlIntegraTitulo.Controls.Add(this.pnlIntegraTittle);
            this.pnlIntegraTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIntegraTitulo.Location = new System.Drawing.Point(0, 0);
            this.pnlIntegraTitulo.Name = "pnlIntegraTitulo";
            this.pnlIntegraTitulo.Size = new System.Drawing.Size(1895, 32);
            this.pnlIntegraTitulo.TabIndex = 8;
            // 
            // pnlIntegraTittle
            // 
            this.pnlIntegraTittle.Controls.Add(this.lblTituloControl);
            this.pnlIntegraTittle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIntegraTittle.Location = new System.Drawing.Point(0, 0);
            this.pnlIntegraTittle.Name = "pnlIntegraTittle";
            this.pnlIntegraTittle.Size = new System.Drawing.Size(1895, 32);
            this.pnlIntegraTittle.TabIndex = 8;
            // 
            // lblTituloControl
            // 
            this.lblTituloControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(64)))), ((int)(((byte)(87)))));
            this.lblTituloControl.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTituloControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloControl.ForeColor = System.Drawing.Color.White;
            this.lblTituloControl.Location = new System.Drawing.Point(0, 0);
            this.lblTituloControl.Name = "lblTituloControl";
            this.lblTituloControl.Size = new System.Drawing.Size(1895, 32);
            this.lblTituloControl.TabIndex = 5;
            this.lblTituloControl.Text = "Titulo";
            this.lblTituloControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlIntegraPrincipal
            // 
            this.pnlIntegraPrincipal.Controls.Add(this.tlbPrincipal);
            this.pnlIntegraPrincipal.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIntegraPrincipal.Location = new System.Drawing.Point(0, 32);
            this.pnlIntegraPrincipal.Name = "pnlIntegraPrincipal";
            this.pnlIntegraPrincipal.Size = new System.Drawing.Size(1895, 27);
            this.pnlIntegraPrincipal.TabIndex = 9;
            this.pnlIntegraPrincipal.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlIntegraPrincipal_MouseMove);
            // 
            // ucIntegraBase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMargin = new System.Drawing.Size(10, 10);
            this.AutoScrollMinSize = new System.Drawing.Size(10, 10);
            this.AutoSize = true;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.pnlIntegraPrincipal);
            this.Controls.Add(this.pnlIntegraTitulo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.Name = "ucIntegraBase";
            this.Size = new System.Drawing.Size(1895, 1000);
            this.Load += new System.EventHandler(this.ucIntegraBase_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ucIntegraBase_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucIntegraBase_MouseClick);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ucIntegraBase_MouseDoubleClick);
            this.MouseCaptureChanged += new System.EventHandler(this.ucIntegraBase_MouseCaptureChanged);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucIntegraBase_MouseDown);
            this.MouseEnter += new System.EventHandler(this.ucIntegraBase_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ucIntegraBase_MouseLeave);
            this.MouseHover += new System.EventHandler(this.ucIntegraBase_MouseHover);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucIntegraBase_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucIntegraBase_MouseUp);
            this.Move += new System.EventHandler(this.ucIntegraBase_Move);
            this.tlbPrincipal.ResumeLayout(false);
            this.tlbPrincipal.PerformLayout();
            this.pnlIntegraTitulo.ResumeLayout(false);
            this.pnlIntegraTittle.ResumeLayout(false);
            this.pnlIntegraPrincipal.ResumeLayout(false);
            this.pnlIntegraPrincipal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStrip tlbPrincipal;
        private System.Windows.Forms.ToolStripMenuItem FirstButton;
        private System.Windows.Forms.ToolStripMenuItem PreviousButton;
        private System.Windows.Forms.ToolStripMenuItem NextButton;
        private System.Windows.Forms.ToolStripMenuItem LastButton;
        private System.Windows.Forms.ToolStripMenuItem SearchButton;
        private System.Windows.Forms.ToolStripMenuItem SaveButton;
        private System.Windows.Forms.ToolStripMenuItem NewButton;
        private System.Windows.Forms.ToolStripMenuItem EditButton;
        private System.Windows.Forms.ToolStripMenuItem UndoButton;
        private System.Windows.Forms.ToolStripMenuItem DeleteButton;
        private System.Windows.Forms.ToolStripMenuItem CloseButton;
        private System.Windows.Forms.Panel pnlIntegraTitulo;
        private System.Windows.Forms.Panel pnlIntegraTittle;
        private System.Windows.Forms.Panel pnlIntegraPrincipal;
        internal System.Windows.Forms.Label lblTituloControl;
	}
}
