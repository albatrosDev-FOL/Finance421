using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraMenu.ValueObjects
{
    public class Vo_MenuItem
    {
        private string _CodeOpM;
        private string _CodeSubm;
        private string _Name;
        private string _Alias;

        public string CodeOpM
        {
            get { return _CodeOpM; }
            set { _CodeOpM = value; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }


        public string Alias
        {
            get { return _Alias; }
            set { _Alias = value; }
        }

        public string CodeSubm
        {
            get { return _CodeSubm; }
            set { _CodeSubm = value; }
        }

        public Vo_MenuItem(string CodeOpMField, string CodeSubmField, string NameField, string AliasField)
        {
            _CodeOpM = CodeOpMField;
            _CodeSubm = CodeSubmField;
            _Name = NameField;
            _Alias = AliasField;
        }
    }
}
