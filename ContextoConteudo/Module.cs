using System.Collections.Generic;
using Balta.Compartilhado;


namespace Balta.ContextoConteudo
{
    public class Module : Base
    {

        public Module()
        {
            Aulas = new List<Aula>();
        }
        public int Order { get; set; }

        public string Title { get; set; }

        public IList<Aula> Aulas { get; set; }
    }
}