using datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace negocio
{
    public class nProgramador
    {
        private dProgramador datosProgramador = new dProgramador();
        public List<Programador> LeerProgramadores()
        {
            return datosProgramador.LeerProgramadores();
        }
    }
}
