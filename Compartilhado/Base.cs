using Balta.NotificacaoContexto;
using System;

namespace Balta.Compartilhado
{
    public abstract class Base : Notifiable
    {
        public Base()
        {
            Id = Guid.NewGuid();
        }
        public Guid Id { get; set; }
    }
}