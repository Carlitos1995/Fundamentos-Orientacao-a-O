using System;
using Balta.ContextoConteudo;
using System.Collections.Generic;
using System.Linq;
using Balta.ContextoAssinatura;

namespace Balta
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
             var curso = new Curso();
             //curso.Nivel= ContextoConteudo.Enums.EConteudoNivel.Avancado 
             foreach (var item in curso.Modules)
             {

             }
             var carreira = new Carreira();
             carreira.Items.Add(new CarreiraItem());
             Console.WriteLine(carreira.TotalCursos);
            */
            var artigos = new List<Artigo>();
            artigos.Add(new Artigo("Artigo sobre POO", "Orientacao Objecto"));
            artigos.Add(new Artigo("Artigo sobre C#", "Csharp"));
            artigos.Add(new Artigo("Artigo sobre .NET", "Dot Net"));

            foreach (var artigo in artigos)
            {
                Console.WriteLine(artigo.Id);
                Console.WriteLine(artigo.Title);
                Console.WriteLine(artigo.Url);
            }

            var cursos = new List<Curso>();
            var cursoOOP = new Curso("Fundamentos POO", "fundamentos-oop");
            var cursoCsharp = new Curso("Fundamentos C#", "fundamentos-Csharp");
            var cursoAspNet = new Curso("ASP.NET", "fundamentos-DotNet");
            cursos.Add(cursoOOP);
            cursos.Add(cursoCsharp);
            cursos.Add(cursoAspNet);

            var carreiras = new List<Carreira>();
            var carreiraDotnet = new Carreira("Especialista .NET", "especialista-dotnet");
            var carreiraItem2 = new CarreiraItem(2, "Aprenda OOP", "", cursoOOP);
            var carreiraItem = new CarreiraItem(1, "Comece por aqui", "", cursoCsharp);
            var carreiraItem3 = new CarreiraItem(3, "Aprenda .NET", "", cursoAspNet);
            carreiraDotnet.Items.Add(carreiraItem2);
            carreiraDotnet.Items.Add(carreiraItem3);
            carreiraDotnet.Items.Add(carreiraItem);
            carreiras.Add(carreiraDotnet);

            foreach (var carreira in carreiras)
            {
                Console.WriteLine(carreira.Title);
                foreach (var item in carreira.Items.OrderBy(X => X.Order))
                {
                    Console.WriteLine($"{item.Order} - {item.Title}");
                    Console.WriteLine(item.Curso?.Title);
                    Console.WriteLine(item.Curso?.Nivel);

                    foreach (var notificacao in item.Notificacaos)
                    {
                        Console.WriteLine($"{notificacao.Propriedade} - {notificacao.Mensagem} ");
                    }

                }

                var payPalAssinatura = new PayPalAssinatura();
                var estudante = new Estudante();

                estudante.CriarAssinatura(payPalAssinatura);
            }

        }
    }
}
