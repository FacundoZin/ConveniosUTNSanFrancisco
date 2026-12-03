using APIconvenios.Application.Contracts.DTOs.Empresa;
using APIconvenios.Application.Validation;
using APIconvenios.Domain.Entities;

namespace APIconvenios.Application.Mappers
{
    public static class EmpresaMapper
    {
        public static Empresa ToEmpresa(this InsertEmpresaDto insertDto)
        {
            if(insertDto.Id == null)
            {
                return new Empresa
                {
                    Nombre = insertDto.Nombre,
                    Cuit = ValidacionCuit.Normalizar(insertDto.Cuit!),
                    Direccion = insertDto.Direccion,
                    Telefono = insertDto.Telefono,
                    Email = insertDto.Email,
                    RazonSocial = insertDto.RazonSocial
                };
            }
            else
            {
                return new Empresa
                {
                    Id = insertDto.Id.Value,
                    Nombre = insertDto.Nombre,
                    Cuit = insertDto.Cuit == null
                        ? null
                        : ValidacionCuit.Normalizar(insertDto.Cuit),
                    Direccion = insertDto.Direccion,
                    Telefono = insertDto.Telefono,
                    Email = insertDto.Email,
                    RazonSocial = insertDto.RazonSocial
                };
            }
        }
    }
}
