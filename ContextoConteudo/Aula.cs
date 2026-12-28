using Balta.ContextoConteudo.Enums;
using Balta.Compartilhado;

namespace Balta.ContextoConteudo
{
    public class Aula : Base
    {
        public int Ordem { get; set; }

        public string Title { get; set; }

        public int DuracaoInMinutes { get; set; }

        public EConteudoNivel Nivel { get; set; }
    }
}