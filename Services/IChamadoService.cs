using appChamados.Models;

namespace appChamados.Services
{
    public interface IChamadoService
    {
        Task<IEnumerable<Chamado>> GetAllAsync();//lista de chamados
        Task<Chamado?> GetByIdAsync(int id);// chamado por id
        Task<Chamado> AddAsync(Chamado chamado);// adicionar chamado
        Task UpdateAsync(Chamado chamado);// atualizar chamado
        Task DeleteAsync(int id);// deletar chamdo
    }
}
