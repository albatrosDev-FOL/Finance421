using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegraExecLogic
{
    public class AppSettings
    {
        private string mstrname;
        private string mstrvalue;

        public string Mstrname
        {
            get
            {
                return mstrname;
            }

            set
            {
                mstrname = value;
            }
        }

        public string Mstrvalue
        {
            get
            {
                return mstrvalue;
            }

            set
            {
                mstrvalue = value;
            }
        }
    }
}
