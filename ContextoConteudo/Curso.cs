using System.Collections.Generic;
using Balta.ContextoConteudo.Enums;

namespace Balta.ContextoConteudo
{
    public class Curso : Conteudo
    {
        public Curso(string title, string url)
           : base(title, url)
        {
            Modules = new List<Module>();
        }

        public string Tag { get; set; }

        public IList<Module> Modules { get; set; }

        public int DuracaoInMinutes { get; set; }

        public EConteudoNivel Nivel { get; set; }
    }
}