using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace IntegraMenuUserC
{
    public partial  class ContainerUFReportView : System.Windows.Forms.Form
    {
        #region Enums
        enum enButtons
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
         //public string Tittle
         //{
         //    //get { return lblTituloControl.Text; }
         //    //set { lblTituloControl.Text = value; }
         //}
         public int tagID
         {
             get { return mtagID; }
             set { mtagID = value; }
         }


        

         #endregion

         public ContainerUFReportView()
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

         private void ContainerUFReportView_Load(object sender, EventArgs e)
         {
           
         }

        private void ContainerUFReportView_MouseMove(object sender, MouseEventArgs e)
        {
            IntegraGlobalVars.Globals.Inactivity = IntegraGlobalVars.Globals.Inactivity + 1;
        }

        private void ContainerUFReportView_Activated(object sender, EventArgs e)
        {
            IntegraGlobalVars.Globals._lostFoclusTime = null;
        }
    }
}
