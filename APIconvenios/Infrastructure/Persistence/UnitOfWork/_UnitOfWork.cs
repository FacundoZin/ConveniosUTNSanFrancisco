using APIconvenios.Infrastructure.Persistence.Data;
using APIconvenios.Application.Abstractions.Persistence;
using APIconvenios.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace APIconvenios.Infrastructure.Persistence.UnitOfWork
{
    public class _UnitOfWork : IUnitOfWork
    {

        private readonly ApplicationDbContext _Context;

        public IDbContextFactory<ApplicationDbContext> _ContextFactory { get; }
        public IConvenioEspecificoRepository _ConvenioEspecificoRepository { get; }
        public IConvenioEspecificoReadRepository _ConvEspReadRepository { get; }
        public IConvenioMarcoRepository _ConvenioMarcoRepository { get; }
        public IConvenioMarcoReadRepository _ConvenioMarcoReadRepository { get; }
        public IEmpresaRepository _EmpresaRepository { get; }
        public ICarreraRepository _CarreraRepository { get; } 
        public IArchivosRepository _ArchivosRepository { get; }
        public IInvolucradosRepository _InvolucradosRepository { get; }


        public _UnitOfWork(ApplicationDbContext applicationDbContext, IConvenioEspecificoRepository convenioEspecificorepo,
            IConvenioEspecificoReadRepository convespreadrepo,
            IConvenioMarcoRepository convmarcRepository, IConvenioMarcoReadRepository convmarcReadRepo, 
            IEmpresaRepository empresaRepository,ICarreraRepository carreraRepository,
            IArchivosRepository archivosRepository, IDbContextFactory<ApplicationDbContext> contextFactory,
            IInvolucradosRepository involucradosRepository)
        {
            _ContextFactory = contextFactory;
            _Context = applicationDbContext;
            _ConvenioEspecificoRepository = convenioEspecificorepo;
            _ConvEspReadRepository = convespreadrepo;
            _ConvenioMarcoRepository = convmarcRepository;
            _ConvenioMarcoReadRepository = convmarcReadRepo;
            _EmpresaRepository = empresaRepository;
            _CarreraRepository = carreraRepository;
            _ArchivosRepository = archivosRepository;
            _InvolucradosRepository = involucradosRepository;   
        }   

        public async Task<int> Save ()
            => await _Context.SaveChangesAsync();

        public void MarkAsExisting<TEntity>(TEntity entity) where TEntity : class
            => _Context.Attach(entity);

        public async Task<IUnitOfWorkTransaction> BeginTransaction()
        {
            var transaction = await _Context.Database.BeginTransactionAsync();
            return new DbContextUnitOfWorkTransaction(transaction);
        }

        private sealed class DbContextUnitOfWorkTransaction : IUnitOfWorkTransaction
        {
            private readonly IDbContextTransaction _transaction;

            public DbContextUnitOfWorkTransaction(IDbContextTransaction transaction)
            {
                _transaction = transaction;
            }

            public Task CommitAsync()
                => _transaction.CommitAsync();

            public Task RollbackAsync()
                => _transaction.RollbackAsync();

            public void Dispose()
                => _transaction.Dispose();

            public ValueTask DisposeAsync()
                => _transaction.DisposeAsync();
        }

    }
}
