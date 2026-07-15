using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Collections.ObjectModel;
using Microsoft.VisualBasic;


namespace IntegraMenuUserC
{
    public partial class ucIntegraBase : UserControl
    {



        #region Enums
        public enum enButtons
        {
            FirstButton,
            PreviousButton,
            NextButton,
            LastButton,
            SearchButton,
            NewButton,
            EditButton,
            SaveButton,
            UndoButton,
            DeleteButton,
            CloseButton
        }


        enum Modulo
        {
            Admnistrador,
            Ventas,
            Tesoreria,
            CxP,
            Contabilidad,
            Cartera,
        }
        #endregion




        public event MostrarManualEventHandler MostrarManual;
        public delegate void MostrarManualEventHandler();
        #region Properties        
        int mtagID;
        bool mShowManual = false;
        bool mShowHeaders = true;
        bool mShowRed = false;


        public bool ShowRed
        {
            set
            {
                mShowRed = value;
                if (mShowRed)
                {
                    lblTituloControl.ForeColor = Color.Red;
                }
                else
                {
                    lblTituloControl.ForeColor = Color.White;
                }
            }
        }
        public string Tittle
        {
            get { return lblTituloControl.Text; }
            set { lblTituloControl.Text = value; }
        }
        public int tagID
        {
            get { return mtagID; }
            set { mtagID = value; }
        }
        public bool ShowManual
        {
            get
            {
                return mShowManual;
            }
            set
            {
                mShowManual = value;
                if (mShowManual)
                {

                }
            }
        }




        public bool ShowHeaders
        {
            get
            {
                return mShowHeaders;
            }
            set
            {
                mShowHeaders = value;
                if (!mShowHeaders)
                {

                }
            }
        }




        #endregion

        public ucIntegraBase()
        {
            InitializeComponent();
            
        }

        private void tlbPrincipal_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            ToolBarClick(tlbPrincipal.Items.IndexOf(e.ClickedItem));
        }

        public virtual void ToolBarClick(int intButtomIndex)
        {

        }

        private void tlbcmdFirst_MouseMove(object sender, MouseEventArgs e)
        {

        }


        public void RecControles(Control control)
        {
            //Recorremos con un ciclo for each cada control que hay en la colección Controls
            //foreach (Control contHijo in control.Controls)
            //{
            //    //Preguntamos si el control tiene uno o mas controles dentro del mismo con la propiedad 'HasChildren'
            //    //Si el control tiene 1 o más controles, entonces llamamos al procedimiento de forma recursiva, para que siga recorriendo los demás controles 
            //    if (contHijo.HasChildren)
            //        this.RecControles(contHijo);
            //    else
            //    if (contHijo is Label)
            //    {
            //        ((Label)contHijo).AutoSize = true;
            //        ((Label)contHijo).Font = new System.Drawing.Font("Microsoft Sans Serif", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //    }
            //    //Aqui va la lógica de lo queramos hacer, en mi ejemplo, voy a pintar de color azul el fondo de todos los controles

            //}
        }




        private void ucIntegraBase_Load(object sender, EventArgs e)
        {
            //Validar si es Historico
            RecControles(this);
            this.lblTituloControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloControl.AutoSize = false;
            if (ConfigurationManager.AppSettings["Isto"] == "1")
            {
                this.NewButton.Visible = false;
                this.SaveButton.Visible = false;
                this.DeleteButton.Visible = false;
                this.EditButton.Visible = false;
            }
            else
            {

                this.NewButton.ShortcutKeys = (Keys)Shortcut.F1;
                this.SaveButton.ShortcutKeys = (Keys)Shortcut.F2;
                this.SearchButton.ShortcutKeys = (Keys)Shortcut.F3;
                this.CloseButton.ShortcutKeys = (Keys)Shortcut.F4;
                this.DeleteButton.ShortcutKeys = (Keys)Shortcut.F5;


                this.NewButton.Visible = true;
                this.SaveButton.Visible = true;
                this.DeleteButton.Visible = true;
                this.EditButton.Visible = true;
            }

            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {

            if (MostrarManual != null)
            {
                MostrarManual();
            }



        }

        private void ucIntegraBase_KeyDown(object sender, KeyEventArgs e)
        {
        }



        public void gTlbDeActivateNavigation()
        {
            int i;
            for (i = 0; i <= 3; i++)
                this.tlbPrincipal.Items[i].Enabled = false;
        }

        public void gTlbActivateNavigation()
        {
            int i;
            for (i = 0; i <= 3; i++)
                this.tlbPrincipal.Items[i].Enabled = true;
        }
        public void gTlbDeActivatedEdition()
        {
            int i;
            for (i = 4; i <= 10; i++)
                this.tlbPrincipal.Items[i].Enabled = false;
        }
        public void gTlbActivatedEdition()
        {
            int i;
            for (i = 4; i <= 10; i++)
                this.tlbPrincipal.Items[i].Enabled = true;
        }

        public void gTlbActivateButton(enButtons Button)
        {
            this.tlbPrincipal.Items[Button.ToString()].Enabled = true;
        }
        public void gTlbDeActivateButton(enButtons Button)
        {
            this.tlbPrincipal.Items[Button.ToString()].Enabled = false;
        }

        private void ucIntegraBase_MouseMove(object sender, MouseEventArgs e)
        {

        }

        private void pnlIntegraPrincipal_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void ucIntegraBase_Move(object sender, EventArgs e)
        {

        }

        private void ucIntegraBase_MouseLeave(object sender, EventArgs e)
        {
        }

        private void ucIntegraBase_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void ucIntegraBase_MouseCaptureChanged(object sender, EventArgs e)
        {
        }

        private void ucIntegraBase_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }

        private void ucIntegraBase_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void ucIntegraBase_MouseEnter(object sender, EventArgs e)
        {
        }

        private void ucIntegraBase_MouseHover(object sender, EventArgs e)
        {
        }

        private void ucIntegraBase_MouseUp(object sender, MouseEventArgs e)
        {

        }
    }
}
