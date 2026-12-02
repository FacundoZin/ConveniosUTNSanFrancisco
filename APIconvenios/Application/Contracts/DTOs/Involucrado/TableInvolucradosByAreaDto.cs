using APIconvenios.Application.Contracts.DTOs.Involucrados;

namespace APIconvenios.Application.Contracts.DTOs.Involucrado
{
    public class TableInvolucradosByAreaDto
    {
        public List<InvolucradosDto> Involucrados { get; set; }
        public int cantidad {  get; set; }  

    }
}
