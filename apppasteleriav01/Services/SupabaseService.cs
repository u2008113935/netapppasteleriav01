using apppasteleriav01.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace apppasteleriav01.Services
{
    /// <summary>
    /// Servicio minimal para consumir la tabla "productos" vía REST de Supabase (PostgREST).
    /// </summary>
    public class SupabaseService
    {
        private readonly HttpClient _http;

        public SupabaseService()
        {
            _http = new HttpClient { BaseAddress = new Uri(SupabaseConfig.SUPABASE_URL) };
            _http.DefaultRequestHeaders.Add("apikey", SupabaseConfig.SUPABASE_ANON_KEY);
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SupabaseConfig.SUPABASE_ANON_KEY);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // GET /rest/v1/productos?select=*
        public async Task<List<Product>> GetProductsAsync()
        {
            try
            {
                var resp = await _http.GetAsync("/rest/v1/productos?select=*");
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync();
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var list = JsonSerializer.Deserialize<List<Product>>(json, opts) ?? new List<Product>();
                return list;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("SupabaseService.GetProductsAsync error: " + ex.Message);
                return new List<Product>();
            }
        }
    }
}