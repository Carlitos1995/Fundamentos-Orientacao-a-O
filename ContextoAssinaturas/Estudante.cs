using Balta.Compartilhado;
using System.Collections.Generic;
using System.Linq;
using Balta.NotificacaoContexto;

namespace Balta.ContextoAssinatura
{
    public class Estudante : Base
    {
        public Estudante()
        {
            Subscriptions = new List<Subscription>();
        }
        public string Nome { get; set; }

        public string Email { get; set; }
        public User User { get; set; }

        public IList<Subscription> Subscriptions { get; set; }

        public void CriarAssinatura(Subscription subscription)
        {
            if (IsPremium)
            {
                AddNotificacao(new Notificacao("Premium", "O aluno já tem uma assinatura Activa."));
                return;
            }

            Subscriptions.Add(subscription);
        }

        public bool IsPremium => Subscriptions.Any(X => !X.IsInactive);


    }
}