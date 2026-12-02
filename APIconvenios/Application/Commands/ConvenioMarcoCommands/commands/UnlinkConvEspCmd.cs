using APIconvenios.Infrastructure.Persistence.UnitOfWork;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Commands.ConvenioMarcoCommands.commands
{
    public class UnlinkConvEspCmd : IConvMarcoCommand
    {
        private readonly int[] _IdsConvEspToUnlink;
        public UnlinkConvEspCmd(int[] idsLink)
        {
            _IdsConvEspToUnlink = idsLink;
        }

        public async Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, _UnitOfWork _UnitOfWork)
        {
            var ConvEspecificos = await _UnitOfWork._ConvenioEspecificoRepository.GetConveniosByIds(_IdsConvEspToUnlink);

            foreach (var ConvEsp in ConvEspecificos)
            {
                convenio.ConveniosEspecificos!.Remove(ConvEsp);
            }
        }

    }
}
