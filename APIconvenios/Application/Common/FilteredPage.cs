namespace APIconvenios.Application.Common
{
    public sealed record FilteredPage<T>(List<T> Items, int TotalItems);
}
