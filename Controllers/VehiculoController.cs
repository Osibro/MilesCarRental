using Microsoft.AspNetCore.Mvc;
using MilesCarRental.Models;

namespace MilesCarRental.Controllers
{
    [ApiController]
    [Route("vehiculo")]
    public class VehiculoController : ControllerBase
    {
        [HttpGet]
        [Route("listar")]
        public dynamic listarVehiculo()
        {

            List<Vehiculo> vehiculos = new List<Vehiculo>()
            {
                new Vehiculo
                {
                    id=1,
                    referencia = "VolksWagen",
                    color = "Azul",                    
                    localidadRecogida = "Cedritos",
                    localidadDevolucion = "Chicó",
                    tiempoLlegada = "10 min",
                },
                new Vehiculo
                {
                    id=2,
                    referencia = "Mazda",
                    color = "Rojo",
                    localidadRecogida = "Pablo Sexto",
                    localidadDevolucion = "Nicolás de Federman",
                    tiempoLlegada = "8 min"
                },
                new Vehiculo
                {
                    id=3,
                    referencia = "Chevrolet",
                    color = "Blanco",
                    localidadRecogida = "Tintal",
                    localidadDevolucion = "Castilla",
                    tiempoLlegada = "6 min"
                },
                new Vehiculo
                {
                    id=4,
                    referencia = "Toyota",
                    color = "Negro",
                    localidadRecogida = "Fontibón",
                    localidadDevolucion = "Engativá",
                    tiempoLlegada = "15 min"
                },
                new Vehiculo
                {
                    id=5,
                    referencia = "Mercedes Benz",
                    color = "Gris",
                    localidadRecogida = "Chapinero",
                    localidadDevolucion = "Teusaquillo",
                    tiempoLlegada = "4 min"
                },
                new Vehiculo
                {
                    id=6,
                    referencia = "Hyundai",
                    color = "Amarillo",
                    localidadRecogida = "La Candelaria",
                    localidadDevolucion = "Las Nieves",
                    tiempoLlegada = "12 min"
                }
            };

            return vehiculos;
        }

        [HttpGet]
        [Route("listarVehiculoLugar")]
        public dynamic listarVehiculoLugar(string lugarRecogida, string lugarDevolucion)
        {

            List<Vehiculo> vehiculos = new List<Vehiculo>()
            {                
                new Vehiculo
                {
                    id=3,
                    referencia = "Chevrolet",
                    color = "Blanco",
                    localidadRecogida = "Tintal",
                    localidadDevolucion = "Castilla",
                    tiempoLlegada = "6 min"
                }
            };

            return vehiculos;
        }

        [HttpPost]
        [Route("guardar")]
        public dynamic guardarvehiculo(Vehiculo vehiculo)
        {
            vehiculo.id = 6;

            return new
            {
                success = true,
                message = "vehiculo Registrado",
                result = vehiculo
            };
        }
    }
}
