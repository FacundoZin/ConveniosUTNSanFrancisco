namespace APIconvenios.Application.Abstractions.Services
{
    public interface IConveniosStateService
    {
        Task MarkConveniosAsFinished(DateOnly finishDate);
    }
}
