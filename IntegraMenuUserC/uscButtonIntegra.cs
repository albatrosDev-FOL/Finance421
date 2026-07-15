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
    public partial class uscButtonIntegra : System.Windows.Forms.Button
    {

        public uscButtonIntegra()
        {
            InitializeComponent();
        }


        private void uscButtonIntegra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.PerformClick();
            }
        }
    }
}
