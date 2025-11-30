using System.Net.Http.Json;
using perfil.front.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace perfil.front.Services
{
    public class PerfilService
    {
        private readonly HttpClient _httpClient;

        // Límite de 2GB (coincide con el Controller para consistencia)
        private const long maxFileSize = 2147483647;

        public PerfilService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // --- CRUD Perfil (JosueAlvarez) ---

        public async Task<List<JosueAlvarezDto>?> GetPerfilesAsync()
        {
            // Solución NRT: Usamos '!'
            return await _httpClient.GetFromJsonAsync<List<JosueAlvarezDto>>("api/JosueAlvarez")!;
        }

        public async Task<JosueAlvarezDto?> GetPerfilByIdAsync(int id)
        {
            try
            {
                // Solución NRT: Usamos '!'
                return await _httpClient.GetFromJsonAsync<JosueAlvarezDto>($"api/JosueAlvarez/{id}")!;
            }
            catch (HttpRequestException)
            {
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeletePerfilAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/JosueAlvarez/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<JosueAlvarezDto?> SavePerfilAsync(JosueAlvarezDto perfil, IBrowserFile? file)
        {
            using var content = new MultipartFormDataContent();

            // Función que asegura el header 'text/plain'.
            Action<string?, string> AddStringContent = (value, name) =>
            {
                // Garantiza que el valor es string.Empty si es nulo.
                var stringContent = new StringContent(value ?? string.Empty);

                // ¡CLAVE! Forzar el Content-Type para el binding en el Controller.
                stringContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
                content.Add(stringContent, name);
            };

            // 1. Agregar campos de texto
            AddStringContent(perfil.Nombre, "Nombre");
            AddStringContent(perfil.Tel, "Tel");
            AddStringContent(perfil.Direccion, "Direccion");
            AddStringContent(perfil.FotoUrl, "FotoUrl"); // Permite que sea null/vacío
            AddStringContent(perfil.Id.ToString(), "Id");

            // 2. Agregar el archivo de imagen
            if (file != null)
            {
                var fileContent = new StreamContent(file.OpenReadStream(maxAllowedSize: maxFileSize));
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                // Clave: 'imageFile' (Coincide con el Controller)
                content.Add(fileContent, "imageFile", file.Name);
            }

            // 3. POST o PUT
            HttpResponseMessage response;
            if (perfil.Id == 0)
            {
                // POST: Crear nuevo
                response = await _httpClient.PostAsync("api/JosueAlvarez", content);
            }
            else
            {
                // PUT: Editar existente
                response = await _httpClient.PutAsync($"api/JosueAlvarez/{perfil.Id}", content);
            }

            if (response.IsSuccessStatusCode)
            {
                // Esto lee el JSON que devuelve el Back-End
                return await response.Content.ReadFromJsonAsync<JosueAlvarezDto>();
            }

            // Si falla la petición 
            return null;
        }

        // --- CRUD Comentarios ---

        public async Task<List<ComentariosDto>?> GetComentariosByPerfilIdAsync(int perfilId)
        {
            return await _httpClient.GetFromJsonAsync<List<ComentariosDto>>($"api/Comentarios/ByProfile/{perfilId}")!;
        }

        public async Task<ComentariosDto?> SaveComentarioAsync(ComentariosDto comentario)
        {
            HttpResponseMessage response;
            if (comentario.Id == 0)
            {
                // POST: Crear nuevo
                response = await _httpClient.PostAsJsonAsync("api/Comentarios", comentario);
            }
            else
            {
                // PUT: Editar existente
                response = await _httpClient.PutAsJsonAsync($"api/Comentarios/{comentario.Id}", comentario);
            }
            if (response.IsSuccessStatusCode)
            {
                // Lee el JSON que devuelve el Controller
                return await response.Content.ReadFromJsonAsync<ComentariosDto>();
            }
            return null;
        }

        public async Task<bool> DeleteComentarioAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Comentarios/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}