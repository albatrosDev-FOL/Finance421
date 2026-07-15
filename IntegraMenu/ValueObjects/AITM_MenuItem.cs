using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IntegraMenu.ValueObjects
{
    public class AITM_MenuItem
    {

        //<TreeViewNode name="mnuAdministrator" value="Administrador" Parent="Root" StateImageKey="Administrador.png" Tag="Administrador" Hab="False">
        private string _name;
        private string _value;
        private string _Parent;
        private string _Tag;
        private string _Hab;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public string Parent
        {
            get { return _Parent; }
            set { _Parent = value; }
        }

        public string Value
        {
            get { return _value; }
            set { _value = value; }
        }


        public string Tag
        {
            get { return _Tag; }
            set { _Tag = value; }
        }

        public string Hab
        {
            get { return _Hab; }
            set { _Hab = value; }
        }

        public AITM_MenuItem(string _nameOption, string _valueOption,string ParentOption, string _TagOption, string _HabOption)
        {
            _name = _nameOption;
            _value = _valueOption;
            _Tag = _TagOption;
            _Hab = _HabOption;
        }
    }
}
