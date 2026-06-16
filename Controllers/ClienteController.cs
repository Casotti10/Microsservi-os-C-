using Fiap.Web.Alunos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Fiap.Web.Alunos.Controllers
{
    public class ClienteController : Controller
    {

        private List<ClienteModel> _clientes;

        public ClienteController()
        {
            _clientes = GerarClientesMocados();
        }

        public IActionResult Index()
        {
            Console.WriteLine(_clientes.Count);

            // Retorna a view enviando a lista de clientes para ser renderizada na tela HTML
            return View(_clientes);
        }

        /**
         * Este método estático GerarClientesMocados 
         * cria uma lista de 5 clientes com dados fictícios
         */
        public static List<ClienteModel> GerarClientesMocados()
        {
            var clientes = new List<ClienteModel>();

            for (int i = 1; i <= 5; i++)
            {
                var cliente = new ClienteModel
                {
                    ClienteId = i,
                    Nome = "Cliente" + i,
                    Sobrenome = "Sobrenome" + i,
                    Email = "cliente" + i + "@example.com",
                    DataNascimento = DateTime.Now.AddYears(-30),
                    Observacao = "Observação do cliente " + i,
                    RepresentanteId = i,
                    Representante = new RepresentanteModel
                    {
                        RepresentanteId = i,
                        NomeRepresentante = "Representante" + i,
                        Cpf = "00000000191"
                    }
                };

                clientes.Add(cliente);
            }

            return clientes;
        }
    }
}