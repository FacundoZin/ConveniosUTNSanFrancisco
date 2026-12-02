namespace APIconvenios.Application.Contracts.DTOs.Filters
{
    public class CountConveniosFirmadosByRangoDto
    {
        public DateOnly desde { get; set; }
        public DateOnly hasta { get; set; }
        public string convenioType { get; set; } = string.Empty;
    }
}
