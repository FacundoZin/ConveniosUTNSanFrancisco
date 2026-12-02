using APIconvenios.Application.Abstractions.Services;
using APIconvenios.Application.Abstractions.Persistence;

namespace APIconvenios.Application.Services
{
    public class ConveniosStateService : IConveniosStateService
    {
        private readonly IConvenioMarcoRepository _convenioMarcoRepository;
        private readonly IConvenioEspecificoRepository _convenioEspecificoRepository;

        public ConveniosStateService(
            IConvenioMarcoRepository convenioMarcoRepository,
            IConvenioEspecificoRepository convenioEspecificoRepository)
        {
            _convenioMarcoRepository = convenioMarcoRepository;
            _convenioEspecificoRepository = convenioEspecificoRepository;
        }

        public async Task MarkConveniosAsFinished(DateOnly finishDate)
        {
            var TaskGetMarcos = _convenioMarcoRepository.SetStateToFinish(finishDate);
            var TaskGetEspecificos = _convenioEspecificoRepository.SetStateTofinish(finishDate);

            await Task.WhenAll(TaskGetMarcos, TaskGetEspecificos);  
        }
    }
}
