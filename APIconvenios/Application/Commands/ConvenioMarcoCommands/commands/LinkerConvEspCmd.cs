using APIconvenios.Application.Commands.ConvenioMarcoCommands;
using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioMarco.commands
{
    public sealed class ConvenioEspecificoNoEncontradoException : Exception
    {
        public ConvenioEspecificoNoEncontradoException(string numeroConvenio)
            : base($"No se encontró el convenio específico con número '{numeroConvenio}'.")
        {
        }
    }

    public class LinkerConvEspCmd : IConvMarcoCommand
    {
        private readonly string _NumeroConvenio;
        public LinkerConvEspCmd(string numeroConvenio)
        {
            _NumeroConvenio = numeroConvenio;
        }

        public async Task ExecuteAsync(APIconvenios.Domain.Entities.ConvenioMarco convenio, IUnitOfWork _UnitOfWork)
        {
            var ConvEspecifico = await _UnitOfWork._ConvenioEspecificoRepository.GetByNumeroConvenio(_NumeroConvenio);

            if (ConvEspecifico == null)
                throw new ConvenioEspecificoNoEncontradoException(_NumeroConvenio);

            convenio.ConveniosEspecificos ??= new List<ConvenioEspecifico>();
            if (!convenio.ConveniosEspecificos.Any(especifico => especifico.Id == ConvEspecifico.Id))
                convenio.ConveniosEspecificos!.Add(ConvEspecifico);

        }
    }
}
