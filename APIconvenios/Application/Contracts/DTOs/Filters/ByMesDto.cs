namespace APIconvenios.Application.Contracts.DTOs.Filters
{
    public class ByMesDto
    {
        public int month { get; set; }
        public int year { get; set; } 
        public string convenioType { get; set; } = string.Empty;
    }
}
