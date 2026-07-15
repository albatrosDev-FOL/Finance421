using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace IntegraMenuUserC
{
    public partial class IntegraForm : Form
    {
        public IntegraForm()
        {
            InitializeComponent();
        }

  



public  void IntegraForm_Load(object sender, EventArgs e)
        {
        IntegraGlobalVars.Globals._lostFoclusTime = null;
             //this.StartPosition = FormStartPosition.CenterParent;
            //this.ShowInTaskbar = true;

        }
    }
}
