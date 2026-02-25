// Esta linha faz referência ao namespace 'Models' no projeto 'Controle_contatos', que provavelmente inclui o arquivo Contato_Model.cs.
// A função dessa referência é importar a classe Contato_Model para que ela possa ser usada como tipo de parâmetro e retorno na interface.
using Controle_contatos.Models;

// INTERFACE COM O PROPOSITO DE ARMAZENAR TODOS OS METODOS NECESSÁRIOS PARA REGISTRAR OS DADOS
namespace Controle_contatos.Repositorio
{
    // método que será usado para adicionar
    // Esta linha faz referência ao arquivo Contato_Model.cs (no namespace Controle_contatos.Models).
    // A função é utilizar a classe Contato_Model como tipo de entrada (parâmetro) e saída (retorno) do método Adicionar,
    // definindo o contrato que qualquer classe que implementar esta interface deverá seguir.
    public interface IContatoRepositorio
    {
        Contato_Model ListarId(int id); // metodo responsável por buscar o ID da linha selecionada da tabela
        List<Contato_Model> BuscarTodos(); // mapeia os dados que foram inseridos na tabela por meio do usuario

        //-> "Contato_Model" O método vai devolver um objeto do tipo Contato_Model (atualizado)
        //-> "Atualizar()" Nome do método
        //-> "Contato_Model contato" Parâmetro de entrada, Recebe o objeto Contato_Model com os dados já modificados
        Contato_Model Adicionar(Contato_Model contato);

        //-> "Contato_Model" O método vai devolver um objeto do tipo Contato_Model (atualizado)
        //-> "Atualizar()" Nome do método
        //-> "Contato_Model contato" Parâmetro de entrada, Recebe o objeto Contato_Model com os dados já modificados
        Contato_Model Atualizar(Contato_Model contato);

        // metodo retorna um booleano toda vez que a deleção ocorre de forma certa
        bool Apagar(int id);
        
    }
}