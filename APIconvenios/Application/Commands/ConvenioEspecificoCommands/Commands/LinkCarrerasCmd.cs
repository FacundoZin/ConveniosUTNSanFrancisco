using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class LinkCarrerasCmd : IConvEspCommand
    {
        private readonly int[] IdsCarreras;
        public LinkCarrerasCmd(int[] idsCarreras)
        {
            this.IdsCarreras = idsCarreras;
        }
        public async Task ExecuteAsync(ConvenioEspecifico Convenio, IUnitOfWork _UnitOfWork)
        {
            Convenio.CarrerasInvolucradas = await _UnitOfWork._CarreraRepository.GetCarrerasByID(IdsCarreras);
        }
    }
}
