using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datos
{
    public class dApp
    {
        private Simulacro_PC2_202520Entities dbcontex = new Simulacro_PC2_202520Entities();

        public List<App> LeerApps()
        {
            return dbcontex.App.Where(a => a.Eliminado == false).ToList();
        }
    }
}
