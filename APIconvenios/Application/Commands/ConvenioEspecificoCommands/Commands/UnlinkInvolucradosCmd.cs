using APIconvenios.Domain.Entities;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Commands.ConvenioEspecificoCommands.Commands
{
    public class UnlinkInvolucradosCmd : IConvEspCommand
    {
        private readonly int[] IdsInvolucrados;
        public UnlinkInvolucradosCmd(int[] IdsInvolucrados)
        {
            this.IdsInvolucrados = IdsInvolucrados;
        }

        public Task ExecuteAsync(ConvenioEspecifico Convenio, IUnitOfWork _UnitOfWork)
        {
            var Involucrados = Convenio.Involucrados!.Where(I => IdsInvolucrados.Contains(I.Id)).ToList();

            foreach (var inv in Involucrados)
                Convenio.Involucrados!.Remove(inv);

            return Task.CompletedTask;
        }
    }
}
