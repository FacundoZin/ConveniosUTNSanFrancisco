using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class LinkToInvolucradosExistentes : IConvEspCommand
    {
        private readonly int[] _idsInvolucrados;
        public LinkToInvolucradosExistentes(int[] idsInvolucrados)
        {
            _idsInvolucrados = idsInvolucrados;
        }
        public async Task ExecuteAsync(ConvenioEspecifico Convenio, IUnitOfWork _UnitOfWork)
        {
            var involucrados = await _UnitOfWork._InvolucradosRepository.GetInvolucradosByIds(_idsInvolucrados);

            foreach(var inv in involucrados)
            {
                Convenio.Involucrados!.Add(inv);
            }
        }
    }
}
