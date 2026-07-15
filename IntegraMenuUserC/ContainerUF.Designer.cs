namespace IntegraMenuUserC
{
    partial class ContainerUF: System.Windows.Forms.Form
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
            this.lblTituloControl = new System.Windows.Forms.Label();
            this.tlbPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlbPrincipal
            // 
            this.tlbPrincipal.AccessibleRole = System.Windows.Forms.AccessibleRole.Application;
            this.tlbPrincipal.AutoSize = false;
            this.tlbPrincipal.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tlbPrincipal.ImageScalingSize = new System.Drawing.Size(40, 40);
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
            this.tlbPrincipal.Location = new System.Drawing.Point(0, 40);
            this.tlbPrincipal.Name = "tlbPrincipal";
            this.tlbPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.tlbPrincipal.Size = new System.Drawing.Size(1323, 35);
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
            this.FirstButton.Size = new System.Drawing.Size(32, 32);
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
            this.PreviousButton.Size = new System.Drawing.Size(32, 32);
            this.PreviousButton.Text = "Anterior";
            // 
            // NextButton
            // 
            this.NextButton.AutoSize = false;
            this.NextButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NextButton.Image = global::IntegraMenuUserC.Properties.Resources.arrow_right;
            this.NextButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NextButton.Name = "NextButton";
            this.NextButton.Size = new System.Drawing.Size(32, 32);
            this.NextButton.Text = "Siguiente";
            // 
            // LastButton
            // 
            this.LastButton.AutoSize = false;
            this.LastButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.LastButton.Image = global::IntegraMenuUserC.Properties.Resources.Last;
            this.LastButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.LastButton.Name = "LastButton";
            this.LastButton.Size = new System.Drawing.Size(32, 32);
            this.LastButton.Text = "Ultimo";
            // 
            // SearchButton
            // 
            this.SearchButton.AutoSize = false;
            this.SearchButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SearchButton.Image = global::IntegraMenuUserC.Properties.Resources.search_lense;
            this.SearchButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(32, 32);
            this.SearchButton.Text = "Buscar";
            // 
            // NewButton
            // 
            this.NewButton.AutoSize = false;
            this.NewButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NewButton.Image = global::IntegraMenuUserC.Properties.Resources.document_file;
            this.NewButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NewButton.Name = "NewButton";
            this.NewButton.Size = new System.Drawing.Size(32, 32);
            this.NewButton.Text = "Nuevo";
            // 
            // EditButton
            // 
            this.EditButton.AutoSize = false;
            this.EditButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.EditButton.Image = global::IntegraMenuUserC.Properties.Resources.pencil_edit;
            this.EditButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.EditButton.Name = "EditButton";
            this.EditButton.Size = new System.Drawing.Size(32, 32);
            this.EditButton.Text = "Editar";
            // 
            // SaveButton
            // 
            this.SaveButton.AutoSize = false;
            this.SaveButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.SaveButton.Image = global::IntegraMenuUserC.Properties.Resources.save_as;
            this.SaveButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(32, 32);
            this.SaveButton.Text = "Guardar";
            // 
            // UndoButton
            // 
            this.UndoButton.AutoSize = false;
            this.UndoButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.UndoButton.Image = global::IntegraMenuUserC.Properties.Resources.undo;
            this.UndoButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.UndoButton.Name = "UndoButton";
            this.UndoButton.Size = new System.Drawing.Size(32, 32);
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
            this.DeleteButton.Size = new System.Drawing.Size(32, 32);
            this.DeleteButton.Text = "Borrar";
            // 
            // CloseButton
            // 
            this.CloseButton.AutoSize = false;
            this.CloseButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.CloseButton.Image = global::IntegraMenuUserC.Properties.Resources.ipod;
            this.CloseButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(32, 32);
            this.CloseButton.Text = "Salir";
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
            this.lblTituloControl.Size = new System.Drawing.Size(1323, 40);
            this.lblTituloControl.TabIndex = 5;
            this.lblTituloControl.Text = "Titulo";
            this.lblTituloControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ContainerUF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1323, 796);
            this.Controls.Add(this.tlbPrincipal);
            this.Controls.Add(this.lblTituloControl);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.Name = "ContainerUF";
            this.Activated += new System.EventHandler(this.ContainerUF_Activated);
            this.Load += new System.EventHandler(this.ContainerUF_Load);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ContainerUF_MouseMove_1);
            this.tlbPrincipal.ResumeLayout(false);
            this.tlbPrincipal.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolStrip tlbPrincipal;
        private System.Windows.Forms.ToolStripMenuItem FirstButton;
        private System.Windows.Forms.ToolStripMenuItem PreviousButton;
        private System.Windows.Forms.ToolStripMenuItem NextButton;
        private System.Windows.Forms.ToolStripMenuItem LastButton;
        private System.Windows.Forms.ToolStripMenuItem SearchButton;
        private System.Windows.Forms.ToolStripMenuItem SaveButton;
        private System.Windows.Forms.ToolStripMenuItem NewButton;
        private System.Windows.Forms.ToolStripMenuItem EditButton;
        private System.Windows.Forms.ToolStripMenuItem DeleteButton;
        private System.Windows.Forms.ToolStripMenuItem CloseButton;
        private System.Windows.Forms.ToolStripMenuItem UndoButton;
        internal System.Windows.Forms.Label lblTituloControl;
    }
}
