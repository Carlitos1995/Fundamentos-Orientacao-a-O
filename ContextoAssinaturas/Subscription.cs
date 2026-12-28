using Balta.Compartilhado;
using System;

namespace Balta.ContextoAssinatura
{
    public class Subscription : Base
    {

        public Plano Plano { get; set; }

        public DateTime? DataFinal { get; set; }

        public bool IsInactive => DataFinal <= DateTime.Now;

    }
}