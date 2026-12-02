namespace APIconvenios.Application.Abstractions.Persistence
{
    public interface IUnitOfWork
    {
        IConvenioEspecificoRepository _ConvenioEspecificoRepository { get; }
        IConvenioEspecificoReadRepository _ConvEspReadRepository { get; }
        IConvenioMarcoRepository _ConvenioMarcoRepository { get; }
        IConvenioMarcoReadRepository _ConvenioMarcoReadRepository { get; }
        IEmpresaRepository _EmpresaRepository { get; }
        ICarreraRepository _CarreraRepository { get; }
        IArchivosRepository _ArchivosRepository { get; }
        IInvolucradosRepository _InvolucradosRepository { get; }

        Task<int> Save();
        Task<IUnitOfWorkTransaction> BeginTransaction();
    }
}
