using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public abstract class Rozhrani
    {
        public bool JeZapnuto { get; protected set; }
        
        public void Zapni()
        {
            JeZapnuto = true;
        }

        public void Vypni()
        {
            JeZapnuto = false;
        }
    }

}
