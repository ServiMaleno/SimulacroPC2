using datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio
{
    public class nApp
    {
        private dApp datosApp = new dApp();
        public List<App> LeerApps()
        {
            return datosApp.LeerApps();
        }
    }
}
