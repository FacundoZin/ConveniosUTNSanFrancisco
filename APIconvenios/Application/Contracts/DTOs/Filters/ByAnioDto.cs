using APIconvenios.Application.Common;

namespace APIconvenios.Application.Contracts.DTOs.Filters
{
    public class ByAnioDto
    {
        public int year { get; set; } 
        public string convenioType { get; set; } = string.Empty;  
    }
}
