// Referencia o namespace Microsoft.AspNetCore.Mvc
// → Traz as classes base Controller, IActionResult, ViewResult, etc.
// Esse é o namespace principal do ASP.NET Core MVC
// Esta linha faz referência ao assembly Microsoft.AspNetCore.Mvc (pacote NuGet)
// Função: permite herdar de Controller e usar tipos como IActionResult, View(), RedirectToAction(), [HttpPost], etc.
using Controle_contatos.Models;
// Esta linha faz referência ao namespace Models → geralmente ao arquivo Contato_Model.cs
// Função: permite usar a classe Contato_Model como tipo de parâmetro na action Criar()
using Controle_contatos.Repositorio;
// Esta linha faz referência ao namespace Repositorio → geralmente ao arquivo IContatoRepositorio.cs
// Função: permite usar a interface IContatoRepositorio para injeção de dependência no construtor
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Controle_contatos.Controllers
{
    // Esta linha faz referência ao arquivo IContatoRepositorio.cs (interface no namespace Repositorio)
    // Função: declara que o controlador depende da abstração (interface) do repositório
    public class Contato_Controller : Controller
    {
        // Esta linha faz referência ao arquivo IContatoRepositorio.cs
        // Função: declara um campo privado readonly para armazenar a instância injetada do repositório
        private readonly IContatoRepositorio _contatoRepositorio;

        // Esta linha faz referência ao arquivo IContatoRepositorio.cs (construtor recebe a interface)
        // Função: recebe via injeção de dependência a implementação concreta do repositório
        // (geralmente ContatoRepositorio.cs registrada no Program.cs)
        public Contato_Controller(IContatoRepositorio contatoRepositorio)
        {
            _contatoRepositorio = contatoRepositorio;
        }

        public IActionResult Index()
        {
            // "_contatoRepositorio" variavel que recebe o conteúdo da interface "IContatoRepositorio";
            // "BuscarTodos()" metodo responsável por listar o conteúdo da tabela
            List<Contato_Model> contatos = _contatoRepositorio.BuscarTodos(); 
            // Referencia o método View() herdado da classe base Controller
            // → Por convenção procura e renderiza o arquivo:
            // Views/Contato_/Index.cshtml
            // Esta linha faz referência (indiretamente) ao arquivo Views/Contato_/Index.cshtml
            // Função: o método View() sem parâmetros procura por padrão a view com o mesmo nome da action
            // no diretório Views/NomeDoController (sem o sufixo Controller)
            return View(contatos);
        }

        public IActionResult Criar()
        {
            // Referencia o método View() herdado da classe base Controller
            // → Por convenção procura e renderiza o arquivo:
            // Views/Contato_/Criar.cshtml
            // Esta linha faz referência (indiretamente) ao arquivo Views/Contato_/Criar.cshtml
            // Função: retorna a view de criação de contato (formulário em branco)
            return View();
        }

        public IActionResult Editar(int id) // parâmetro serve para identificar o id selecionado na página index
        {
// nessa linha está sendo usado a variavel que representa a classe "ContatoRepositorio" + o metodo "ListarId()" com o parametro "id" declarado na action
            Contato_Model contato = _contatoRepositorio.ListarId(id); 
            // Referencia o método View() herdado da classe base Controller
            // → Por convenção procura e renderiza o arquivo:
            // Views/Contato_/Editar.cshtml
            // Esta linha faz referência (indiretamente) ao arquivo Views/Contato_/Editar.cshtml
            return View(contato);
        }

        public IActionResult Confirmar_apagar(int id)
        {
// nessa linha está sendo usado a variavel que representa a classe "ContatoRepositorio" + o metodo "ListarId()" com o parametro "id" declarado na action
            Contato_Model contato = _contatoRepositorio.ListarId(id);
            // Referencia o método View() herdado da classe base Controller
            // → Por convenção procura e renderiza o arquivo:
            // Views/Contato_/Apagar.cshtml
            // Esta linha faz referência (indiretamente) ao arquivo Views/Contato_/Apagar.cshtml
            // (nome da action é Confirmar_apagar, mas convenção procura Apagar.cshtml em muitos projetos)
            return View(contato);
        }

        public IActionResult Apagar(int id)
        {
            try
            {
                bool apagado = _contatoRepositorio.Apagar(id);
                if (apagado)
                {
                    TempData["Mensagem_sucesso"] = "Contato apagado com sucesso";
                }
                else
                {
                    TempData["Mensagem_erro"] = "ocorreu erro ao apagar o contato";
                }

                    // depois que essa action for acionada o usuário será redirecionado para página "Index"
                    return RedirectToAction("Index");
            }
            catch (System.Exception erro)
            {
                // variavel temporária que armazena a mensagem abaixo 
                TempData["Mensagem_erro"] = $"ocorreu um erro: {erro.Message} durante o processo de deleção do dado";
                return RedirectToAction("Index");
            }

        }

        // Por padrão toda action recebe o método get, esse que está declarado abaixo de "[HttpPost]" receberá o método post
        [HttpPost]
        // Esta linha faz referência ao arquivo Contato_Model.cs (no namespace Models)
        // Função: o parâmetro contato é uma instância da classe de modelo que será preenchida
        // automaticamente pelo model binding a partir dos dados do formulário POST
        public IActionResult Criar(Contato_Model contato)
        {
            // tenta executar o código abaixo
            try
            {
                // condição verifica se a função do data notation é certa
                if (ModelState.IsValid)
                {
                    // Esta linha faz referência ao arquivo ContatoRepositorio.cs (implementação de IContatoRepositorio)
                    // Função: chama o método de negócio para persistir o novo contato no banco
                    _contatoRepositorio.Adicionar(contato);

                    // variavel temporária que armazena a mensagem abaixo 
                    TempData["Mensagem_sucesso"] = "Contato cadastrado com sucesso";

                    // Esta linha faz referência (indiretamente) à action Index() deste mesmo controlador
                    // Função: após salvar, redireciona o usuário de volta para a listagem de contatos
                    return RedirectToAction("Index");
                }
                return View(contato);
            }

            // se der errado "System.Exception" faz a consulta do erro, "erro" armazena a mensagem de erro na variável
            catch (System.Exception erro)
            {
                // variavel temporária que armazena a mensagem abaixo 
                TempData["Mensagem_erro"] = $"ocorreu um erro: {erro.Message} durante o processo de adição de dados";

                // Esta linha faz referência (indiretamente) à action Index() deste mesmo controlador
                // Função: após salvar, redireciona o usuário de volta para a listagem de contatos
                return RedirectToAction("Index");
            }

        }

        // Por padrão toda action recebe o método get, esse que está declarado abaixo de "[HttpPost]" receberá o método post
        [HttpPost]
        // Esta linha faz referência ao arquivo Contato_Model.cs (no namespace Models)
        // Função: o parâmetro contato é uma instância da classe de modelo que será preenchida
        // automaticamente pelo model binding a partir dos dados do formulário POST
        public IActionResult Alterar(Contato_Model contato)
        {
            try
            {
                // condição verifica se a função do data notation é certa
                if (ModelState.IsValid)
                {
                    // Esta linha faz referência ao arquivo ContatoRepositorio.cs (implementação de IContatoRepositorio)
                    // Função: chama o método de negócio para persistir o novo contato no banco
                    _contatoRepositorio.Atualizar(contato);

                    // variavel temporária que armazena a mensagem abaixo 
                    TempData["Mensagem_sucesso"] = "Contato editado com sucesso";

                    // Esta linha faz referência (indiretamente) à action Index() deste mesmo controlador
                    // Função: após salvar, redireciona o usuário de volta para a listagem de contatos
                    return RedirectToAction("Index");
                }
                return View("Editar", contato);

            }
            catch(System.Exception erro)
            {
                // variavel temporária que armazena a mensagem abaixo 
                TempData["Mensagem_erro"] = $"ocorreu um erro: {erro.Message} durante o processo de alteração de dados";

                // Esta linha faz referência (indiretamente) à action Index() deste mesmo controlador
                // Função: após salvar, redireciona o usuário de volta para a listagem de contatos
                return RedirectToAction("Index");

            }

        }
    }
}


/*
OBSERVAÇÕES:
O nome do controller é Contato_Controller (com underline no final).
→ Isso faz com que o ASP.NET Core procure as views na pasta Views/Contato_/ (com underline).
Normalmente os controllers são nomeados sem underline no final: ContatoController.
Se você mudar para ContatoController, as views passarão a ser procuradas em Views/Contato/.
Todas as actions estão retornando apenas View() sem parâmetros → isso significa que ainda não estão passando nenhum modelo (Model) para as views.
No futuro você provavelmente vai querer fazer algo como:C#return

View(new ContatoModel());
// ou
return View(contatoExistente);
*/