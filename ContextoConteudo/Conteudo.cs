using System;
using Balta.Compartilhado;

namespace Balta.ContextoConteudo
{
    public abstract class Conteudo : Base
    {
        public Conteudo(string title, string url)
        {

            Title = title;
            Url = url;
        }



        public string Title { get; set; }


        public string Url { get; set; }
    }
}