using appChamados.Models;

namespace appChamados.Services
{
    public interface IFuncionarioService
    {
        Task<IEnumerable<Funcionario>> GetAllAsync();// função assicrona que retorna uma lista de funcionarios
        Task<Funcionario?> GetByIdAsync(int id);// função assincrona que retorna um funcionario especifico
        Task AddAsync(Funcionario funcionario);// adiciona um funcionario
        Task UpdateAsync(Funcionario funcionario); // atualiza funcionario
        Task DeleteAsync(int id); // deleta funcionario
    }
}
