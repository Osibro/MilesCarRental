namespace MilesCarRental.Models
{
    public class Vehiculo
    {
        public int id { get; set; }
        public string referencia { get; set; }
        public string color { get; set; }
        public string localidadRecogida { get; set; }
        public string localidadDevolucion {  get; set; }
        public string tiempoLlegada { get; set; }
    }
}
