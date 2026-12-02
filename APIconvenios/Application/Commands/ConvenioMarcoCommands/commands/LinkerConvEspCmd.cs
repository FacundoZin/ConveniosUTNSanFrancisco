using APIconvenios.Application.Commands.ConvenioMarcoCommands;
using APIconvenios.Domain.Entities;
using APIconvenios.Infrastructure.Persistence.UnitOfWork;

namespace APIconvenios.Application.Commands.ConvenioMarco.commands
{
    public class LinkerConvEspCmd : IConvMarcoCommand
    {
        private readonly string _NumeroConvenio;
        public LinkerConvEspCmd(string numeroConvenio)
        {
            _NumeroConvenio = numeroConvenio;
        }

        public async Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, _UnitOfWork _UnitOfWork)
        {
            var ConvEspecifico = await _UnitOfWork._ConvenioEspecificoRepository.GetByNumeroConvenio(_NumeroConvenio);

            if (ConvEspecifico != null)
                convenio.ConveniosEspecificos!.Add(ConvEspecifico);

        }
    }
}
