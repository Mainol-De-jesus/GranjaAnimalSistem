using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public class SalidaAnimalBLL
    {
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();

        public static void CrearSalida(SalidaAnimal objSalida)
        {
            db.SalidaAnimal.Add(objSalida);
            db.SaveChanges();
        }

        public static void ActualizarSalida(SalidaAnimal objAnimal)
        {
            SalidaAnimal ActualizarSalida = new SalidaAnimal();

            ActualizarSalida = db.SalidaAnimal.First(e => e.SalidaID == objAnimal.SalidaID);
            ActualizarSalida.AnimalID = objAnimal.AnimalID;
            ActualizarSalida.AsignacionAnimalID = objAnimal.AsignacionAnimalID;
            ActualizarSalida.Motivo = objAnimal.Motivo;
            ActualizarSalida.UsuarioID = objAnimal.UsuarioID;
            ActualizarSalida.FechaRegistroSalida = objAnimal.FechaRegistroSalida;
            ActualizarSalida.FechaCaso = objAnimal.FechaCaso;
            ActualizarSalida.Observaciones = objAnimal.Observaciones;
            db.Entry(ActualizarSalida).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static object GetAllSalidas()
        {
            var listaSalidas = (from salida in db.SalidaAnimal
                                join animal in db.Animal on salida.AnimalID equals animal.AnimalID
                                join establo in db.Establo on salida.AsignacionAnimalID equals establo.EstabloID
                                join usuario in db.Usuarios on salida.UsuarioID equals usuario.UsuarioID
                                select new
                                {
                                    ID = salida.SalidaID,
                                    ANIMAL = animal.AnimalID,
                                    Establo = establo.NombreEstablo,
                                    Motivo = salida.Motivo,
                                    Fecha_Registro = salida.FechaRegistroSalida,
                                    Fecha_Caso = salida.FechaCaso,
                                    Observaciones = salida.Observaciones,
                                    Usuario = usuario.NombreUsuario
                                }).ToList();

            return listaSalidas;
        }



    }
}
