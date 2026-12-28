using Balta.NotificacaoContexto;
using Balta.Compartilhado;

namespace Balta.ContextoConteudo
{
    public class CarreiraItem : Base
    {

        public CarreiraItem(
            int order,
            string title,
            string descricao,
             Curso curso)
        {
            if (curso == null)
                AddNotificacao(new Notificacao("Curso", "Curso Inválido"));

            Order = order;
            Title = title;
            Descricao = descricao;
            Curso = curso;
        }

        public int Order { get; set; }

        public string Title { get; set; }

        public string Descricao { get; set; }

        public Curso Curso { get; set; }
    }
}