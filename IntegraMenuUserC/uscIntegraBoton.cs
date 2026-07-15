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
    public partial class uscIntegraBoton : System.Windows.Forms.Button
    {
        public uscIntegraBoton()
        {
            InitializeComponent();
        }

        public uscIntegraBoton(bool Validate)
        {
            InitializeComponent();
            if (ConfigurationManager.AppSettings["Isto"] == "1")
            {
                this.Enabled = false;
            }
        }


        private void uscIntegraBoton_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.PerformClick();
            }
        }

      
        
       
    }
}
