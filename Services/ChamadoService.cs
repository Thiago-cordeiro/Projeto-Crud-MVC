using appChamados.Data;
using appChamados.Models;
using Microsoft.EntityFrameworkCore;

namespace appChamados.Services
{
    public class ChamadoService : IChamadoService
    {
        private readonly AppDbContext _context;

        public ChamadoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Chamado>> GetAllAsync()
        {
            return await _context.Chamados.ToListAsync();

        }
        public async Task<Chamado?> GetByIdAsync(int id) 
        { 
            return await _context.Chamados.FindAsync(id);
        }
        public async Task<Chamado> AddAsync(Chamado chamado)
        {
            _context.Chamados.Add(chamado);
            await _context.SaveChangesAsync();
            return chamado;
        }

        public async Task UpdateAsync(Chamado chamado)
        {
            _context.Entry(chamado).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var chamado = await _context.Chamados.FindAsync(id);
            if (chamado != null)
            {
                _context.Chamados.Remove(chamado);
                await _context.SaveChangesAsync();
            }
        }
    }
}
