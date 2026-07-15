using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace IntegraMenuUserC
{
    public partial  class ContainerUF : System.Windows.Forms.Form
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

         #region Properties        
         int mtagID;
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


        

         #endregion

         public ContainerUF()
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


        private void ContainerUF_MouseMove(object sender, MouseEventArgs e)
        {

        }
        private void ContainerUF_Load(object sender, EventArgs e)
         {
             if (ConfigurationManager.AppSettings["Isto"] == "1")
             {
                 this.NewButton.Visible = false;
                 this.SaveButton.Visible = false;
                 this.DeleteButton.Visible = false;
                 this.SearchButton.Visible = false;
                 this.EditButton.Visible = false;
             }
             else
             {
                 this.NewButton.Visible = true;
                 this.SaveButton.Visible = true;
                 this.DeleteButton.Visible = true;
                 this.SearchButton.Visible = true;
                 this.EditButton.Visible = true;
             }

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

        private void ContainerUF_MouseMove_1(object sender, MouseEventArgs e)
        {
            IntegraGlobalVars.Globals.Inactivity = IntegraGlobalVars.Globals.Inactivity + 1;
        }

        private void ContainerUF_Activated(object sender, EventArgs e)
        {
            IntegraGlobalVars.Globals._lostFoclusTime = null;
        }
    }
}
