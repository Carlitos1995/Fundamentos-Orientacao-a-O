using System.Collections.Generic;
using System.Linq;

namespace Balta.NotificacaoContexto
{
    public abstract class Notifiable
    {
        public List<Notificacao> Notificacaos { get; set; }
        public Notifiable()
        {
            Notificacaos = new List<Notificacao>();
        }

        public void AddNotificacao(Notificacao notificacao)
        {
            Notificacaos.Add(notificacao);
        }

        public void AddNotificacoes(IEnumerable<Notificacao> notificacaos)
        {
            Notificacaos.AddRange(notificacaos);
        }

        public bool IsInvalid => Notificacaos.Any();
    }
}