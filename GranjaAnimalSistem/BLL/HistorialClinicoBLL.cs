using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOS
{
    public class HistorialClinicoBLL
    {
        public static HistorialClinicoDTO ObtenerHistorialClinico(int animalId)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                var animal = db.Animal.FirstOrDefault(a => a.AnimalID == animalId);
                if (animal == null) return null;

                var diagnostico = db.DiagnosticoAnimal.FirstOrDefault(d => d.AnimalID == animalId);
                if (diagnostico == null) return null;

                var enfermedades = db.DetalleDiagnosticoAnimal
                    .Where(dd => dd.DiagnosticoID == diagnostico.DiagnosticoID)
                    .Select(dd => new EnfermedadDTO
                    {
                        Enfermedad = dd.Enfermedades.NombreEnfermedad,
                        TipoDiagnostico = dd.TipoDiagnostico != null ? dd.TipoDiagnostico.Nombre : "N/A",
                        DescripcionDetalle = dd.DescripcionDetalle
                    }).ToList();

                var tratamiento = db.Tratamiento
                    .Where(t => t.DiagnosticoID == diagnostico.DiagnosticoID)
                    .Select(t => new TratamientoDTO
                    {
                        TipoTratamiento = t.TipoTratamiento.Nombre,
                        FechaInicio = t.FechaInicio ?? DateTime.MinValue,
                        FechaFin = t.FechaFin,
                        Estado = t.Estado,
                        UsuarioTratamiento = t.Usuarios.NombreUsuario
                    }).FirstOrDefault();

                var aplicacionesRaw = db.AplicacionTratamiento
                 .Where(at => at.DetalleTratamiento.Tratamiento.DiagnosticoID == diagnostico.DiagnosticoID)
                 .ToList(); // Ejecutamos en memoria

                var aplicaciones = aplicacionesRaw.Select(at =>
                {
                    decimal dosis = 0;
                    decimal.TryParse(at.DosisAplicada, out dosis);

                    return new AplicacionDTO
                    {
                        Medicamento = at.DetalleTratamiento.Articulo.Nombre,
                        FechaAplicacion = at.FechaAplicacion ?? DateTime.MinValue,
                        DosisAplicada = dosis,
                        Medida = at.Medida,
                        UsuarioAplicador = at.Usuarios.NombreUsuario,
                        Observaciones = at.Observaciones
                    };
                }).ToList();


                var evolucion = db.AnimalesEnfermos
                    .Where(e => e.AnimalID == animalId)
                    .OrderByDescending(e => e.FechaInicio)
                    .Select(e => new EvolucionDTO
                    {
                        Estado = e.Estado,
                        FechaInicio = e.FechaInicio,
                        FechaRecuperacion = e.FechaRecuperacion,
                        Observaciones = e.Observaciones
                    }).FirstOrDefault();

                return new HistorialClinicoDTO
                {
                    AnimalID = animal.AnimalID,
                    Especie = animal.Especie.NombreEspecie,
                    Raza = animal.Raza.NombreRaza,
                    FechaDiagnostico = diagnostico.FechaDiagnostico,
                    Condicion = diagnostico.CondicionAnimal.TipoCondicion,
                    UsuarioDiagnostico = diagnostico.Usuarios.NombreUsuario,
                    ObservacionesDiagnostico = diagnostico.Descripcion,
                    Enfermedades = enfermedades,
                    Tratamiento = tratamiento,
                    Aplicaciones = aplicaciones,
                    Evolucion = evolucion
                };
            }
        }

    }
}
