using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datos
{
    public class dProgramador
    {
        private Simulacro_PC2_202520Entities dbcontex = new Simulacro_PC2_202520Entities();

        public List<Programador> LeerProgramadores()
        {
            return dbcontex.Programador.Where(p => p.Eliminado == false).ToList();
        }
    }
}
