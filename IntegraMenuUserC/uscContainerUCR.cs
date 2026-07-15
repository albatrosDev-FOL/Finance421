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
    public partial  class uscContainerUCR : UserControl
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
                 public int tagID
         {
             get { return mtagID; }
             set { mtagID = value; }
         }

                 public string Titulo
                 {
                     get { return lblTituloControl.Text; }
                     set { lblTituloControl.Text = value; }
                 }
        

         #endregion

         public uscContainerUCR()
         {
             InitializeComponent();
         }      

         private void tlbPrincipal_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
         {
            
         }

         public virtual void ToolBarClick(int intButtomIndex)
         {

         }

         private void tlbcmdFirst_MouseMove(object sender, MouseEventArgs e)
         {
             
         }

         private void ucIntegraBase_Load(object sender, EventArgs e)
         {
            

         }

        private void uscContainerUCR_MouseMove(object sender, MouseEventArgs e)
        {
            IntegraGlobalVars.Globals.Inactivity = IntegraGlobalVars.Globals.Inactivity + 1;
        }
    }
}
