using DALL;
using DALL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AplicarTratamientoBLL
    {

        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        // 1. Guardar nueva aplicación
        public static void GuardarAplicacion(AplicacionTratamiento nuevaAplicacion)
        {
            nuevaAplicacion.FechaRegistro = DateTime.Now;
            db.AplicacionTratamiento.Add(nuevaAplicacion);
            db.SaveChanges();
        }

        // 2. Actualizar una aplicación existente
        public static void ActualizarAplicacion(AplicacionTratamiento aplicacionModificada)
        {
            var existente = db.AplicacionTratamiento.Find(aplicacionModificada.AplicacionID);
            if (existente != null)
            {
                existente.FechaAplicacion = aplicacionModificada.FechaAplicacion;
                existente.DosisAplicada = aplicacionModificada.DosisAplicada;
                existente.Medida = aplicacionModificada.Medida;
                existente.Observaciones = aplicacionModificada.Observaciones;
                existente.UsuarioID = aplicacionModificada.UsuarioID;
                db.SaveChanges();
            }
        }

        // 3. Listar todas las aplicaciones
        public static List<AplicacionTratamiento> ObtenerTodas()
        {
            return db.AplicacionTratamiento.ToList();
        }

        // 4. Obtener una aplicación por ID
        public static AplicacionTratamiento ObtenerPorID(int aplicacionID)
        {
            return db.AplicacionTratamiento.FirstOrDefault(a => a.AplicacionID == aplicacionID);
        }

        // 5. Obtener aplicaciones por DetalleTratamientoID (opcional)
        public static List<AplicacionTratamiento> ObtenerPorDetalle(int detalleID)
        {
            return db.AplicacionTratamiento
                     .Where(a => a.DetalleTratamientoID == detalleID)
                     .ToList();
        }

        public static List<AnimalesTratadosDTO> ObtenerAnimalesTratados()
        {
            var consulta = (from t in db.Tratamiento
                            join d in db.DiagnosticoAnimal on t.DiagnosticoID equals d.DiagnosticoID
                            join dd in db.DetalleDiagnosticoAnimal on t.DiagnosticoID equals dd.DetalleID
                            join a in db.Animal on d.AnimalID equals a.AnimalID
                            join dt in db.DetalleTratamiento on t.TratamientoID equals dt.TratamientoID
                            join app in db.AplicacionTratamiento on dt.DetalleTratamientoID equals app.DetalleTratamientoID
                            join enf in db.Enfermedades on dd.EnfermedadID equals enf.EnfermedadID
                            join art in db.Articulo on dt.ArticuloID equals art.ArticuloID
                            join tipoTrat in db.TipoTratamiento on t.TipoTratamientoID equals tipoTrat.TipoTratamientoID
                            select new AnimalesTratadosDTO
                            {
                                TratamientoID = t.TratamientoID,
                                AnimalID = a.AnimalID,
                                Animal = a.NombreAnimal,
                                Enfermedad = enf.NombreEnfermedad,
                                TipoTratamiento = tipoTrat.Nombre,
                                Medicamento = art.Nombre,
                                DosisAplicada = app.DosisAplicada,
                                Medida = app.Medida,
                                FechaAplicacion = (DateTime)app.FechaAplicacion,
                                FechaRegistro = (DateTime)app.FechaRegistro,
                                UsuarioID = (int)app.UsuarioID
                            }).ToList();

            return consulta;
        }

    }
}
