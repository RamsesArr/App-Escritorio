using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_Escritorio
{
    public class Api
    {
        HttpClient cliente = new HttpClient();
        string url = "https://localhost:5001/api/productos";// AQUI VA LA URL DE LA API QUE SE VA CONSUMIR EN MI CASO NO LA TENGO PERO LA PONGO EN CLASES PARA QUE FUNCIONE EL PROYECTO

        public async Task<string> get()
        {
            var res = await cliente.GetAsync(url);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> getId(string id)
        {
            var res = await cliente.GetAsync(url + "/" + id);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> post(string json)
        {
            var contenido = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await cliente.PostAsync(url, contenido);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> put(string id, string json)
        {
            var contenido = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await cliente.PutAsync(url + "/" + id, contenido);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> delete(string id)
        {
            var res = await cliente.DeleteAsync(url + "/" + id);
            return await res.Content.ReadAsStringAsync();
        }
    }

}
