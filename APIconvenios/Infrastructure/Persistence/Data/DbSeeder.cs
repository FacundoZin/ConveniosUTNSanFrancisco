using System.Globalization;
using System.Text;
using APIconvenios.Domain.Enums;
using APIconvenios.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APIconvenios.Infrastructure.Persistence.Data
{
    public static class DbSeeder
    {
        private static readonly string[] NombresEmpresas =
        [
            "Servicios Tecnológicos del Centro",
            "Cooperativa Agroindustrial Los Aromos",
            "Metalúrgica Horizonte",
            "Laboratorio BioNexo",
            "Energía Sustentable del Oeste",
            "Logística Ruta 19",
            "Alimentos Monte Claro",
            "Construcciones Andinas",
            "Sistemas Integrales del Litoral",
            "Agropecuaria La Cañada",
            "Mecánica Industrial San Justo",
            "Gestión Ambiental Circular",
            "Electrónica del Parque",
            "Industrias Plásticas del Centro",
            "Consultora de Procesos Delta",
            "Frigorífico Valle Verde",
            "Redes y Telecomunicaciones Alfa",
            "Farmacéutica Nova Vida",
            "Talleres Ferroviarios del Centro",
            "Producción Láctea La Esperanza",
            "Infraestructura Urbana del Este",
            "Servicios Médicos Integrados",
            "Automatización Industrial Prisma",
            "Cooperativa de Energía Regional"
        ];

        private static readonly (string Nombre, string Apellido)[] PersonasDemo =
        [
            ("Lucía", "Gómez"),
            ("Martín", "Pérez"),
            ("Camila", "Rodríguez"),
            ("Santiago", "Fernández"),
            ("Valentina", "López"),
            ("Tomás", "Martínez"),
            ("Julieta", "García"),
            ("Mateo", "Sánchez"),
            ("Agustina", "Romero"),
            ("Nicolás", "Torres"),
            ("Milagros", "Díaz"),
            ("Joaquín", "Álvarez"),
            ("Florencia", "Ruiz"),
            ("Benjamín", "Acosta"),
            ("Victoria", "Medina"),
            ("Facundo", "Herrera"),
            ("Micaela", "Castro"),
            ("Franco", "Ortiz"),
            ("Carolina", "Molina"),
            ("Lautaro", "Suárez"),
            ("Mariana", "Ríos"),
            ("Emiliano", "Silva"),
            ("Paula", "Navarro"),
            ("Agustín", "Peralta"),
            ("Daniela", "Cabrera"),
            ("Gabriel", "Vega"),
            ("Rocío", "Ibarra"),
            ("Ramiro", "Quiroga"),
            ("Elena", "Figueroa"),
            ("Pedro", "Méndez"),
            ("Sofía", "Benítez"),
            ("Carlos", "Moreno")
        ];

        private static readonly string[] TiposConvenio =
        [
            "Pasantía profesional",
            "Asistencia técnica",
            "Capacitación",
            "Proyecto de investigación",
            "Práctica profesional"
        ];

        private static readonly string[] Calles =
        [
            "Bv. 9 de Julio",
            "Av. del Libertador",
            "Belgrano",
            "Iturraspe",
            "Av. Rosario de Santa Fe",
            "Córdoba",
            "Av. Juan B. Justo",
            "25 de Mayo"
        ];

        public static void Seed(ApplicationDbContext context, string directorioDocumentos)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentException.ThrowIfNullOrWhiteSpace(directorioDocumentos);

            Console.WriteLine("Eliminando datos existentes para re-sembrar...");
            context.ArchivosAdjuntos.ExecuteDelete();
            context.ConveniosEspecificos.ExecuteDelete();
            context.ConveniosMarcos.ExecuteDelete();
            context.Involucrados.ExecuteDelete();
            context.Empresas.ExecuteDelete();
            Console.WriteLine("Datos eliminados correctamente.");

            Console.WriteLine("Iniciando siembra de datos ficticios para demostración...");

            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var random = new Random(20261202);
            var empresas = CrearEmpresas();
            context.Empresas.AddRange(empresas);
            context.SaveChanges();

            var conveniosMarcos = CrearConveniosMarcos(empresas, hoy, random);
            context.ConveniosMarcos.AddRange(conveniosMarcos);
            context.SaveChanges();

            var carreras = context.Carreras.OrderBy(carrera => carrera.Id).ToList();
            if (carreras.Count == 0)
                throw new InvalidOperationException("No hay áreas disponibles para sembrar los convenios.");

            var involucrados = CrearInvolucrados(carreras);
            context.Involucrados.AddRange(involucrados);
            context.SaveChanges();

            var conveniosEspecificos = new List<ConvenioEspecifico>();
            var indiceEspecifico = 0;

            for (var indiceMarco = 0; indiceMarco < conveniosMarcos.Count; indiceMarco++)
            {
                var convenioMarco = conveniosMarcos[indiceMarco];
                var cantidadEspecificos = 3 + indiceMarco % 3;

                for (var indiceLocal = 0; indiceLocal < cantidadEspecificos; indiceLocal++)
                {
                    var convenioEspecifico = CrearConvenioEspecifico(
                        convenioMarco,
                        empresas[indiceMarco].Nombre,
                        indiceEspecifico,
                        indiceLocal,
                        hoy,
                        carreras,
                        involucrados,
                        random);

                    conveniosEspecificos.Add(convenioEspecifico);
                    indiceEspecifico++;
                }
            }

            context.ConveniosEspecificos.AddRange(conveniosEspecificos);
            context.SaveChanges();

            var archivos = CrearArchivosAdjuntos(
                conveniosMarcos,
                conveniosEspecificos,
                empresas,
                directorioDocumentos);
            context.ArchivosAdjuntos.AddRange(archivos);
            context.SaveChanges();

            Console.WriteLine("Siembra completada:");
            Console.WriteLine($"- {empresas.Count} empresas con convenio marco asociado");
            Console.WriteLine($"- {conveniosMarcos.Count} convenios marco");
            Console.WriteLine($"- {conveniosEspecificos.Count} convenios específicos");
            Console.WriteLine($"- {involucrados.Count} personas involucradas");
            Console.WriteLine($"- {carreras.Count} áreas disponibles");
            Console.WriteLine($"- {archivos.Count} archivos PDF de demostración descargables");
            Console.WriteLine($"- Estados de marcos: {ContarPorEstado(conveniosMarcos, convenio => convenio.Estado)}");
            Console.WriteLine($"- Estados de específicos: {ContarPorEstado(conveniosEspecificos, convenio => convenio.Estado)}");
        }

        private static List<Empresa> CrearEmpresas()
        {
            return NombresEmpresas.Select((nombre, indice) => new Empresa
            {
                Nombre = nombre,
                RazonSocial = $"{nombre} {new[] { "S.A.", "S.R.L.", "Cooperativa" }[indice % 3]}",
                Cuit = GenerarCuit(indice + 1),
                Direccion = $"{Calles[indice % Calles.Length]} {120 + indice * 37}, San Francisco, Córdoba",
                Telefono = $"+54 3564 410-{indice + 1:000}",
                Email = $"contacto.demo.{indice + 1:00}@example.com"
            }).ToList();
        }

        private static List<ConvenioMarco> CrearConveniosMarcos(
            IReadOnlyList<Empresa> empresas,
            DateOnly hoy,
            Random random)
        {
            var convenios = new List<ConvenioMarco>();

            for (var indice = 0; indice < empresas.Count; indice++)
            {
                var estado = indice < 4
                    ? EstadoConvenio.Borrador
                    : indice < 14
                        ? EstadoConvenio.Vigente
                        : EstadoConvenio.Finalizado;

                DateOnly? fechaFirma = null;
                DateOnly? fechaFin = null;

                if (estado == EstadoConvenio.Vigente)
                {
                    fechaFirma = hoy.AddDays(-random.Next(365, 1461));
                    fechaFin = hoy.AddDays(random.Next(365, 1096));
                }
                else if (estado == EstadoConvenio.Finalizado)
                {
                    fechaFin = hoy.AddDays(-random.Next(30, 731));
                    fechaFirma = fechaFin.Value.AddDays(-random.Next(730, 2191));
                }

                var numeroConvenio = fechaFirma.HasValue
                    ? $"CM-{fechaFirma.Value.Year}-{indice + 1:000}"
                    : null;

                convenios.Add(new ConvenioMarco
                {
                    numeroconvenio = numeroConvenio,
                    Titulo = $"Convenio Marco de Cooperación Universitaria con {empresas[indice].Nombre}",
                    FechaFirmaConvenio = fechaFirma,
                    FechaFin = fechaFin,
                    ComentarioOpcional = estado == EstadoConvenio.Borrador
                        ? "Propuesta ficticia pendiente de revisión institucional."
                        : "Registro ficticio preparado para la demostración.",
                    Estado = estado,
                    NumeroResolucion = fechaFirma.HasValue
                        ? $"RES-CD-{indice + 1:000}/{fechaFirma.Value.Year}"
                        : null,
                    Refrendado = fechaFirma.HasValue && indice % 3 != 0,
                    EmpresaId = empresas[indice].Id
                });
            }

            return convenios;
        }

        private static List<Involucrados> CrearInvolucrados(IReadOnlyList<Area> carreras)
        {
            var roles = Enum.GetValues<Roles>();

            return PersonasDemo.Select((persona, indice) =>
            {
                var rol = roles[indice % roles.Length];
                var esExterno = rol == Roles.Externo;

                return new Involucrados
                {
                    Nombre = persona.Nombre,
                    Apellido = persona.Apellido,
                    Email = $"persona.demo.{indice + 1:00}@example.com",
                    Telefono = $"+54 9 3564 430-{indice + 1:000}",
                    Legajo = rol == Roles.Alumno ? 50000 + indice : null,
                    RolInvolucrado = rol,
                    IdCarrera = esExterno ? null : carreras[indice % carreras.Count].Id
                };
            }).ToList();
        }

        private static ConvenioEspecifico CrearConvenioEspecifico(
            ConvenioMarco convenioMarco,
            string nombreEmpresa,
            int indice,
            int indiceLocal,
            DateOnly hoy,
            IReadOnlyList<Area> carreras,
            IReadOnlyList<Involucrados> involucrados,
            Random random)
        {
            var estado = convenioMarco.Estado switch
            {
                EstadoConvenio.Borrador => EstadoConvenio.Borrador,
                EstadoConvenio.Finalizado => EstadoConvenio.Finalizado,
                _ => indiceLocal switch
                {
                    2 => EstadoConvenio.Finalizado,
                    3 => EstadoConvenio.Borrador,
                    _ => EstadoConvenio.Vigente
                }
            };

            DateOnly? fechaFirma = null;
            DateOnly? fechaInicio = null;
            DateOnly? fechaFin = null;

            if (estado == EstadoConvenio.Vigente)
            {
                fechaFirma = hoy.AddDays(-random.Next(30, 366));
                fechaInicio = fechaFirma.Value.AddDays(random.Next(14, 91));

                var diasHastaFinMarco = convenioMarco.FechaFin!.Value.DayNumber - hoy.DayNumber;
                var diasHastaFinEspecifico = random.Next(90, Math.Min(365, diasHastaFinMarco) + 1);
                fechaFin = hoy.AddDays(diasHastaFinEspecifico);
            }
            else if (estado == EstadoConvenio.Finalizado)
            {
                var fechaInicioMarco = convenioMarco.FechaFirmaConvenio!.Value;
                var fechaLimiteFin = convenioMarco.Estado == EstadoConvenio.Vigente
                    ? hoy.AddDays(-1)
                    : convenioMarco.FechaFin!.Value;
                var diasDisponibles = fechaLimiteFin.DayNumber - fechaInicioMarco.DayNumber;
                var maximoDesplazamientoFirma = Math.Min(150, diasDisponibles / 2);
                var desplazamientoFirma = random.Next(30, maximoDesplazamientoFirma + 1);
                var desplazamientoFin = random.Next(0, Math.Min(180, diasDisponibles / 3) + 1);

                fechaFirma = fechaInicioMarco.AddDays(desplazamientoFirma);
                fechaInicio = fechaFirma.Value.AddDays(random.Next(14, 91));
                fechaFin = fechaLimiteFin.AddDays(-desplazamientoFin);
            }

            var numeroConvenio = fechaFirma.HasValue
                ? $"CE-{fechaFirma.Value.Year}-{indice + 1:000}"
                : null;
            var numeroResolucion = fechaFirma.HasValue
                ? $"RES-CD-CE-{indice + 1:000}/{fechaFirma.Value.Year}"
                : null;

            var convenio = new ConvenioEspecifico
            {
                numeroconvenio = numeroConvenio,
                TituloConvenio = $"{TiposConvenio[indice % TiposConvenio.Length]} - {nombreEmpresa} - {indiceLocal + 1}",
                FechaFirmaConvenio = fechaFirma,
                FechaInicioActividades = fechaInicio,
                FechaFinConvenio = fechaFin,
                ComentarioOpcional = estado == EstadoConvenio.Borrador
                    ? "Propuesta ficticia pendiente de revisión; todavía no tiene fechas ni resolución."
                    : "Registro ficticio preparado para la demostración.",
                Estado = estado,
                EsActa = indice % 4 == 0,
                NumeroResolucion = numeroResolucion,
                Refrendado = numeroResolucion != null && indice % 3 != 0,
                ConvenioMarcoId = convenioMarco.Id,
                EmpresaId = convenioMarco.EmpresaId
            };

            var cantidadCarreras = 1 + indice % 3;
            for (var indiceCarrera = 0; indiceCarrera < cantidadCarreras; indiceCarrera++)
            {
                var carrera = carreras[(indice + indiceCarrera * 3) % carreras.Count];
                convenio.CarrerasInvolucradas!.Add(carrera);
            }

            var cantidadInvolucrados = 1 + indice % 3;
            for (var indiceInvolucrado = 0; indiceInvolucrado < cantidadInvolucrados; indiceInvolucrado++)
            {
                var involucrado = involucrados[(indice * 3 + indiceInvolucrado * 7) % involucrados.Count];
                convenio.Involucrados!.Add(involucrado);
            }

            return convenio;
        }

        private static List<ArchivosAdjuntos> CrearArchivosAdjuntos(
            IReadOnlyList<ConvenioMarco> conveniosMarcos,
            IReadOnlyList<ConvenioEspecifico> conveniosEspecificos,
            IReadOnlyList<Empresa> empresas,
            string directorioDocumentos)
        {
            var directorioDemostracion = Path.Combine(
                Path.GetFullPath(directorioDocumentos),
                "seed-demo");
            Directory.CreateDirectory(directorioDemostracion);

            var archivos = new List<ArchivosAdjuntos>();

            for (var indice = 0; indice < conveniosMarcos.Count; indice++)
            {
                var convenio = conveniosMarcos[indice];
                var identificador = convenio.numeroconvenio ?? $"CM-BORRADOR-{indice + 1:000}";
                var titulo = $"Convenio Marco de Cooperación Universitaria con {empresas[indice].Nombre}";
                var nombreArchivo = $"DEMO_SEED_{identificador}.pdf";

                archivos.Add(CrearArchivoPdf(
                    directorioDemostracion,
                    nombreArchivo,
                    "Convenio marco",
                    identificador,
                    titulo,
                    convenioMarcoId: convenio.Id));
            }

            var especificosConAdjunto = conveniosEspecificos
                .Where((_, indice) => indice % 5 == 0)
                .Take(20);

            var indiceEspecifico = 0;
            foreach (var convenio in especificosConAdjunto)
            {
                var identificador = convenio.numeroconvenio ?? $"CE-BORRADOR-{indiceEspecifico + 1:000}";
                var nombreArchivo = $"DEMO_SEED_{identificador}.pdf";

                archivos.Add(CrearArchivoPdf(
                    directorioDemostracion,
                    nombreArchivo,
                    "Convenio específico",
                    identificador,
                    convenio.TituloConvenio,
                    convenioEspecificoId: convenio.Id));

                indiceEspecifico++;
            }

            return archivos;
        }

        private static ArchivosAdjuntos CrearArchivoPdf(
            string directorio,
            string nombreArchivo,
            string tipoConvenio,
            string numeroConvenio,
            string titulo,
            int? convenioMarcoId = null,
            int? convenioEspecificoId = null)
        {
            var ruta = Path.Combine(directorio, nombreArchivo);
            File.WriteAllBytes(ruta, CrearPdfDemostrativo(tipoConvenio, numeroConvenio, titulo));

            return new ArchivosAdjuntos
            {
                NombreArchivo = nombreArchivo,
                RutaArchivo = ruta,
                ContentType = "application/pdf",
                ConvenioMarcoId = convenioMarcoId,
                ConvenioEspecificoId = convenioEspecificoId
            };
        }

        private static byte[] CrearPdfDemostrativo(string tipoConvenio, string numeroConvenio, string titulo)
        {
            var tituloRecortado = titulo.Length > 72 ? $"{titulo[..69]}..." : titulo;
            var lineas = new[]
            {
                "DOCUMENTO DE DEMOSTRACION - SIN VALIDEZ LEGAL",
                $"{tipoConvenio}: {numeroConvenio}",
                tituloRecortado,
                "Contenido ficticio generado para la demostracion del sistema."
            };
            var contenidoPagina = new StringBuilder()
                .AppendLine("BT")
                .AppendLine("/F1 16 Tf")
                .AppendLine("50 790 Td")
                .AppendLine($"({EscaparTextoPdf(lineas[0])}) Tj")
                .AppendLine("0 -36 Td")
                .AppendLine("/F1 12 Tf")
                .AppendLine($"({EscaparTextoPdf(lineas[1])}) Tj")
                .AppendLine("0 -28 Td")
                .AppendLine($"({EscaparTextoPdf(lineas[2])}) Tj")
                .AppendLine("0 -28 Td")
                .AppendLine($"({EscaparTextoPdf(lineas[3])}) Tj")
                .Append("ET")
                .ToString();

            var objetos = new[]
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
                $"<< /Length {Encoding.ASCII.GetByteCount(contenidoPagina)} >>\nstream\n{contenidoPagina}\nendstream"
            };

            using var pdf = new MemoryStream();
            Escribir("%PDF-1.4\n");

            var offsets = new List<long> { 0 };
            for (var indice = 0; indice < objetos.Length; indice++)
            {
                offsets.Add(pdf.Position);
                Escribir($"{indice + 1} 0 obj\n{objetos[indice]}\nendobj\n");
            }

            var inicioTablaReferencias = pdf.Position;
            Escribir($"xref\n0 {objetos.Length + 1}\n");
            Escribir("0000000000 65535 f \n");
            foreach (var offset in offsets.Skip(1))
                Escribir($"{offset.ToString("D10", CultureInfo.InvariantCulture)} 00000 n \n");

            Escribir($"trailer\n<< /Size {objetos.Length + 1} /Root 1 0 R >>\n");
            Escribir($"startxref\n{inicioTablaReferencias.ToString(CultureInfo.InvariantCulture)}\n%%EOF");
            return pdf.ToArray();

            void Escribir(string texto)
            {
                var bytes = Encoding.ASCII.GetBytes(texto);
                pdf.Write(bytes, 0, bytes.Length);
            }
        }

        private static string EscaparTextoPdf(string texto)
        {
            var sinAcentos = texto.Normalize(NormalizationForm.FormD)
                .Where(caracter =>
                    CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark &&
                    caracter >= ' ' &&
                    caracter <= '~');

            return string.Concat(sinAcentos)
                .Replace("\\", "\\\\")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }

        private static string GenerarCuit(int secuencia)
        {
            var cuerpo = (30000000 + 1000 + secuencia).ToString("D8", CultureInfo.InvariantCulture);
            var prefijo = "30";
            var digito = CalcularDigitoVerificador(prefijo, cuerpo);

            if (digito == 10)
            {
                prefijo = "33";
                digito = CalcularDigitoVerificador(prefijo, cuerpo);
            }

            if (digito == 11)
                digito = 0;

            return $"{prefijo}-{cuerpo}-{digito}";
        }

        private static int CalcularDigitoVerificador(string prefijo, string cuerpo)
        {
            var digitos = prefijo + cuerpo;
            var ponderaciones = new[] { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
            var suma = digitos.Select((digito, indice) =>
                (digito - '0') * ponderaciones[indice]).Sum();

            return 11 - suma % 11;
        }

        private static string ContarPorEstado<T>(
            IEnumerable<T> elementos,
            Func<T, EstadoConvenio> obtenerEstado)
        {
            return string.Join(", ", Enum.GetValues<EstadoConvenio>()
                .Select(estado => $"{estado}: {elementos.Count(elemento => obtenerEstado(elemento) == estado)}"));
        }
    }
}
