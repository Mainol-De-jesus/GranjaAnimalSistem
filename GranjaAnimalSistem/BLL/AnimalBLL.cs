using DALL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
   public  class AnimalBLL
    {
        //Instancias 

        public static List<Animal> ListadoAnimal = new List<Animal>();
        private static GestionAnimalesDBEntities db = new GestionAnimalesDBEntities();


        //Metodos

        #region Metodos
        public static int CrearAnimal(Animal animal)
        {
            using (var db = new GestionAnimalesDBEntities())
            {
                db.Animal.Add(animal);
                db.SaveChanges();
                return animal.AnimalID; // Retornar el ID generado
            }
        }

        public static void ActualizarAnimal(Animal objAnimal)
        {
            Animal AnimalActualizar = new Animal();

            AnimalActualizar = db.Animal.First(e => e.AnimalID == objAnimal.AnimalID);
            AnimalActualizar.NombreAnimal = objAnimal.NombreAnimal;
            AnimalActualizar.EspecieID = objAnimal.EspecieID;
            AnimalActualizar.RazaID = objAnimal.RazaID;
            AnimalActualizar.ProcedenciaID = objAnimal.ProcedenciaID;
            AnimalActualizar.FechaRegistro = objAnimal.FechaRegistro;
            AnimalActualizar.Sexo = objAnimal.Sexo;
            AnimalActualizar.Peso = objAnimal.Peso;
            AnimalActualizar.UsuarioID = objAnimal.UsuarioID;
            AnimalActualizar.Estado = objAnimal.Estado;
            db.Entry(AnimalActualizar).State = EntityState.Modified;
            db.SaveChanges();
        }

        public static object GetAllAnimales()
        {
            var ListaAnimales = (from Animal in db.Animal
                                 join Especie in db.Especie on Animal.EspecieID equals Especie.EspecieID
                                 join Raza in db.Raza on Animal.RazaID equals Raza.RazaID
                                 join Procedencia in db.Procedencia on Animal.ProcedenciaID equals Procedencia.ProcedenciaID
                                 join Usuarios in db.Usuarios on Animal.UsuarioID equals Usuarios.UsuarioID
                                 where Animal.Estado == "Activo"  // <-- Aquí filtras por Estado
                                 select new
                                 {
                                     ID = Animal.AnimalID,
                                     ESPECIE = Especie.NombreEspecie,
                                     RAZA = Raza.NombreRaza,
                                     PROCEDENCIA = Procedencia.NombreProcedencia,
                                     SEXO = Animal.Sexo,
                                     PESO = Animal.Peso,
                                     FECHA_REGISTRO = Animal.FechaRegistro,
                                     ESTADO = Animal.Estado,
                                     USUARIO = Usuarios.NombreUsuario
                                 }).ToList();

            return ListaAnimales;
        }


        public static void Eliminar(int id)
        {


            // Buscar el animal en la base de datos
            var animal = db.Animal.FirstOrDefault(a => a.AnimalID == id);
            // Eliminar el animal
            db.Animal.Remove(animal);
            db.SaveChanges();

        }

        public static object Buscar(string criterio)
        {

            criterio = criterio.ToLower(); // Convertir el criterio a minúsculas para búsqueda insensible a mayúsculas

            var ListaAnimales = (from animal in db.Animal
                                 join especie in db.Especie on animal.EspecieID equals especie.EspecieID
                                 join raza in db.Raza on animal.RazaID equals raza.RazaID
                                 join procedencia in db.Procedencia on animal.ProcedenciaID equals procedencia.ProcedenciaID
                                 join Usuarios in db.Usuarios on animal.UsuarioID equals Usuarios.UsuarioID
                                 where animal.NombreAnimal.ToLower().Contains(criterio) ||
                                       animal.AnimalID.ToString().Contains(criterio) ||
                                       especie.NombreEspecie.ToLower().Contains(criterio) ||
                                       raza.NombreRaza.ToLower().Contains(criterio)
                                 select new
                                 {
                                     ID = animal.AnimalID,
                                     NOMBRE_ANIMAL = animal.NombreAnimal,
                                     ESPECIE = especie.NombreEspecie,
                                     RAZA = raza.NombreRaza,
                                     PROCEDENCIA = procedencia.NombreProcedencia,
                                     SEXO = animal.Sexo,
                                     PESO = animal.Peso,
                                     FECHA_REGISTRO = animal.FechaRegistro,
                                     ESTADO = animal.Estado,
                                     USUARIO = Usuarios.NombreUsuario
                                 }).ToList();

            return ListaAnimales; // Retorna el listado en el mismo formato que GetAllAnimales
        }


        public static object BuscarAvanzado(string idAnimal, int? especieID, int? razaID)
        {
            var query = from animal in db.Animal
                        join especie in db.Especie on animal.EspecieID equals especie.EspecieID
                        join raza in db.Raza on animal.RazaID equals raza.RazaID
                        join procedencia in db.Procedencia on animal.ProcedenciaID equals procedencia.ProcedenciaID
                        join usuario in db.Usuarios on animal.UsuarioID equals usuario.UsuarioID
                        select new
                        {
                            ID = animal.AnimalID,
                            NOMBRE_ANIMAL = animal.NombreAnimal,
                            ESPECIE = especie.NombreEspecie,
                            RAZA = raza.NombreRaza,
                            PROCEDENCIA = procedencia.NombreProcedencia,
                            SEXO = animal.Sexo,
                            PESO = animal.Peso,
                            FECHA_REGISTRO = animal.FechaRegistro,
                            ESTADO = animal.Estado,
                            USUARIO = usuario.NombreUsuario
                        };

            if (!string.IsNullOrEmpty(idAnimal))
            {
                query = query.Where(a => a.ID.ToString().Contains(idAnimal));
            }

            if (especieID.HasValue)
            {
                query = query.Where(a => db.Especie.FirstOrDefault(e => e.NombreEspecie == a.ESPECIE).EspecieID == especieID.Value);
            }

            if (razaID.HasValue)
            {
                query = query.Where(a => db.Raza.FirstOrDefault(r => r.NombreRaza == a.RAZA).RazaID == razaID.Value);
            }

            return query.ToList();
        }


        public static Animal GetAnimalByID(int id)
        {
            return db.Animal.FirstOrDefault(a => a.AnimalID == id);
        }



        // Método para dar de baja un animal cuando se registra en SalidaAnimal
        public static void DarSalidaAnimal(int animalID)
        {
            var animal = db.Animal.FirstOrDefault(a => a.AnimalID == animalID);
            if (animal != null)
            {
                animal.Estado = "Inactivo"; // Lo marcamos como inactivo
                db.SaveChanges();
            }

        }

        //Esta lista es para cargarla al momento de asignar un animal a produccion, que solo se carguen los animales activos
        public static List<Animal> GetAnimalesActivos()
        {
            return db.Animal.Where(a => a.Estado == "Activo").ToList();
        }


        public static void SacarAnimalDeProduccion(int animalID)
        {
          
                var animal = db.Animal.Find(animalID);
                if (animal != null)
                {
                    animal.Estado = "Activo";
                    db.SaveChanges();
                }
            
        }

        #endregion
    }
}
