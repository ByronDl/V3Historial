using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


namespace HistorialV3
{
    internal class ArchivoHistorial
    {
        private string ruta = "historial.json";

        public void Guardar(List<Historial> lista)
        {
            string json = JsonConvert.SerializeObject(lista, Formatting.Indented);

            File.WriteAllText(ruta, json);
        }

        public List<Historial> Leer()
        {
            if (!File.Exists(ruta))
            {
                return new List<Historial>();
            }

            string json = File.ReadAllText(ruta);

            return JsonConvert.DeserializeObject<List<Historial>>(json)
                   ?? new List<Historial>();
        }
    }
}
