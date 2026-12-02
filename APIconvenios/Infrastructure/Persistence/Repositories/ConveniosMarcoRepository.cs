using APIconvenios.Domain.Enums;
using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIconvenios.Infrastructure.Persistence.Repositories
{
    public class ConveniosMarcoRepository : IConvenioMarcoRepository
    {
        private readonly ApplicationDbContext _Context;
        private readonly IDbContextFactory<ApplicationDbContext> _Factory;

        public ConveniosMarcoRepository(ApplicationDbContext context, IDbContextFactory<ApplicationDbContext> factory)
        {
            _Context = context;
            _Factory = factory;
        }

        public async Task<ConvenioMarco?> GetByid(int id)
        {
            var convenio = await _Context.ConveniosMarcos.Include(c => c.Empresa).FirstOrDefaultAsync(c => c.Id == id);
            if (convenio == null) return null;
            return convenio;
        }

        public void Delete(ConvenioMarco convenio)
        {
            _Context.ConveniosMarcos.Remove(convenio);
        }

        public void CreateConvenio(ConvenioMarco convenioMarco)
        {
            _Context.ConveniosMarcos.Add(convenioMarco);
        }

        public void ModificarConvenioMarco(ConvenioMarco convenioMarcoActualizado)
        {
            _Context.ConveniosMarcos.Update(convenioMarcoActualizado);
        }

        public IQueryable<ConvenioMarco> GetQueryByFiltering()
        {
            return _Context.ConveniosMarcos.Include(c => c.Empresa).AsNoTracking().AsQueryable();
        }

        public async Task<ConvenioMarco?> GetByNumeroConvenio(string Numero)
        {
            var convenio = await _Context.ConveniosMarcos.FirstOrDefaultAsync(c => c.numeroconvenio == Numero);
            if (convenio == null) return null;
            return convenio;
        }


        public async Task SetStateToFinish(DateOnly date)
        {
            using var context = _Factory.CreateDbContext();
            await context.ConveniosMarcos.Where(c => c.FechaFin == date)
                .ExecuteUpdateAsync(convenios => convenios.SetProperty(conv => conv.Estado, conv => EstadoConvenio.Finalizado));
        }
    }
}
