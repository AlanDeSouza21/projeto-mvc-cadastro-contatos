// Esta linha faz referência ao namespace 'Dados' no projeto 'Controle_contatos', que provavelmente inclui arquivos como BancoContext.cs. A função dessa referência é importar classes e tipos definidos nesse namespace, permitindo o uso de entidades como BancoContext no código atual.
using Controle_contatos.Dados;
// Esta linha faz referência ao namespace 'Models' no projeto 'Controle_contatos', que provavelmente inclui arquivos como Contato_Model.cs. A função dessa referência é importar classes e tipos definidos nesse namespace, permitindo o uso de modelos como Contato_Model no código atual.
using Controle_contatos.Models;

namespace Controle_contatos.Repositorio
{
    // Esta linha faz referência ao arquivo IContatoRepositorio.cs (provavelmente localizado no namespace Controle_contatos.Repositorio ou em um diretório de interfaces), que define a interface IContatoRepositorio. A função dessa referência é implementar a interface, garantindo que a classe ContatoRepositorio forneça os métodos necessários para o repositório de contatos.
    public class ContatoRepositorio : IContatoRepositorio
    {
        // Esta linha faz referência ao arquivo BancoContext.cs (no namespace Controle_contatos.Dados), que define a classe BancoContext derivada de DbContext. A função dessa referência é declarar um campo para armazenar o contexto do banco de dados, usado para operações de dados.
        private readonly BancoContext _bancoContext;
        // variável privada que serve apenas para leitura no contexto de "BancoContext" com o nome de "_bancoContext" o underline é uma boa prática para mostrar
        // que a variavel e privada
        // Esta linha faz referência ao arquivo BancoContext.cs (no namespace Controle_contatos.Dados), que define a classe BancoContext. A função dessa referência é injetar o contexto do banco de dados no construtor via injeção de dependência, permitindo que a classe acesse o banco de dados.
        public ContatoRepositorio(BancoContext bancoContext)
        {
            _bancoContext = bancoContext;
        }

        // método da interface para listar os dados presentes na tabela que foram inseridos pelo usuario
        public List<Contato_Model> BuscarTodos()
        {
            // retorna + contexto do banco + nome da tabela + comando ToList()
            return _bancoContext.Contatos.ToList();
        }

        public Contato_Model ListarId(int id)
        {
            // Contexto + tabela contatos + "FirstOrDefault(x => x.Id == id)" esse comando serve para buscar o primeiro ou único registro
            return _bancoContext.Contatos.FirstOrDefault(x => x.Id == id);
        }

        // Esta linha faz referência ao arquivo IContatoRepositorio.cs (no namespace Controle_contatos.Repositorio ou similar), que define o método Adicionar na interface, e ao arquivo Contato_Model.cs (no namespace Controle_contatos.Models), que define a classe Contato_Model. A função dessa referência é implementar o método da interface para adicionar um contato, usando o modelo de dados.

        public Contato_Model Atualizar(Contato_Model contato)
        {
            Contato_Model contatoDB = ListarId(contato.Id); // retorna o que está relacionado com o ID da linha em questão
            if (contatoDB == null) throw new System.Exception("foi detectado dados nulos"); // se a linha for nula joga um erro
            contatoDB.Nome = contato.Nome; // a variavel que foi usada anteriomente está sendo usada aqui também para retornar o valor dessa coluna
            contatoDB.Email = contato.Email; // a variavel que foi usada anteriomente está sendo usada aqui também para retornar o valor dessa coluna
            contatoDB.Celular = contato.Celular; // a variavel que foi usada anteriomente está sendo usada aqui também para retornar o valor dessa coluna
            _bancoContext.Contatos.Update(contatoDB); // faz o update
            _bancoContext.SaveChanges(); // salva as mudanças
            return contatoDB; // retorna os dados atualizados 
        }

        Contato_Model IContatoRepositorio.Adicionar(Contato_Model contato)
        {
            // GRAVAR NO BANCO DE DADOS
            // Esta linha faz referência ao arquivo BancoContext.cs (no namespace Controle_contatos.Dados), onde Contatos é um DbSet<Contato_Model> definido no contexto. A função dessa referência é adicionar um novo contato ao conjunto de dados do banco de dados.
            _bancoContext.Contatos.Add(contato);
            // Esta linha faz referência ao arquivo BancoContext.cs (no namespace Controle_contatos.Dados), que herda de DbContext e inclui o método SaveChanges. A função dessa referência é persistir as alterações no banco de dados SQL Server.
            _bancoContext.SaveChanges();
            return contato;

        }

        public bool Apagar(int id)
        {
            Contato_Model contatoDB = ListarId(id); // busca o contato pelo id que está como parâmetro no método

            if (contatoDB == null) throw new System.Exception("houve um erro na tentativa de deleção"); // se estiver nulo ocorre o erro

            _bancoContext.Contatos.Remove(contatoDB); // os dados que foram inseridos na variável "contatoDB" através da função "ListarId(id)" são removidos

            _bancoContext.SaveChanges(); // salva a exclusão

            return true; // retorna true
        }
    }
}
