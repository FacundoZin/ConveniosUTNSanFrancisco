namespace APIconvenios.Application.Contracts.DTOs.Empresa
{
    public class EmpresaDto
    {
        public int Id { get; set; } 
        public string Nombre_Empresa { get; set; }
        public string? RazonSocial { get; set; }
        public string? Cuit { get; set; }
        public string? Direccion_Empresa { get; set; }
        public string? Telefono_Empresa { get; set; }
        public string? Email_Empresa { get; set; }
    }
}
