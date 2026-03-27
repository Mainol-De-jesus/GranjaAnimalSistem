using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DiagnosticoAnimalBLL
    {
        public static List<DiagnosticoAnimal> ListadoDiagnosticos = new List<DiagnosticoAnimal>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        public static void CrearDiagnostico(DiagnosticoAnimal objDiagnostico)
        {
            db.DiagnosticoAnimal.Add(objDiagnostico);
            db.SaveChanges();
        }


        public static void ActualizarDiagnostico(DiagnosticoAnimal objDiagnostico)
        {
            DiagnosticoAnimal Actualizar = new DiagnosticoAnimal();

            Actualizar = db.DiagnosticoAnimal.First(e => e.DiagnosticoID == objDiagnostico.DiagnosticoID);
            Actualizar.AsignacionAnimalID = objDiagnostico.AsignacionAnimalID;
            Actualizar.AnimalID = objDiagnostico.AnimalID;
            Actualizar.CondicionID = objDiagnostico.DiagnosticoID;
            Actualizar.FechaDiagnostico = objDiagnostico.FechaDiagnostico;
            Actualizar.Descripcion = objDiagnostico.Descripcion;
            Actualizar.UsuarioID = objDiagnostico.UsuarioID; ;
            db.Entry(Actualizar).State = EntityState.Modified;
            db.SaveChanges();
        }


        public static object GetAllDiagnosticos()
        {
            var diagnosticos = (from d in db.DiagnosticoAnimal
                                join e in db.AsignacionEstabloAnimal on d.AsignacionAnimalID equals e.AsignacionAnimalID
                                join est in db.Establo on e.EstabloID equals est.EstabloID
                                join a in db.Animal on d.AnimalID equals a.AnimalID
                                join u in db.Usuarios on d.UsuarioID equals u.UsuarioID
                                join c in db.CondicionAnimal on d.CondicionID equals c.CondicionID
                                select new
                                {
                                    DiagnosticoID = d.DiagnosticoID,
                                    NombreEstablo = est.NombreEstablo,
                                    AnimalID = a.AnimalID,
                                    NombreUsuario = u.NombreUsuario,
                                    CondicionID = c.CondicionID,           // <-- Agrega el CondicionID
                                    CondicionNombre = c.TipoCondicion,
                                    Descripcion = d.Descripcion,
                                    FechaDiagnostico = d.FechaDiagnostico
                                }).ToList();

            return diagnosticos;
        }


    }



}
