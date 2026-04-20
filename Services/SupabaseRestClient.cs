using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceCenter.Services
{
    internal sealed class SupabaseRestClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public SupabaseRestClient()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("apikey", SupabaseOptions.Key);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SupabaseOptions.Key);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = false
            };
        }

        public async Task<List<T>> GetListAsync<T>(string table, Dictionary<string, string> query = null)
        {
            var response = await _httpClient.GetAsync(BuildUri(table, query)).ConfigureAwait(false);
            await EnsureSuccess(response).ConfigureAwait(false);

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var data = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);
            return data ?? new List<T>();
        }

        public async Task<T> InsertAsync<T>(string table, object payload)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, BuildUri(table));
            request.Headers.Add("Prefer", "return=representation");
            request.Content = CreateJsonContent(payload);

            var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
            await EnsureSuccess(response).ConfigureAwait(false);

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var data = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);
            if (data == null || data.Count == 0)
            {
                return default(T);
            }

            return data[0];
        }

        public async Task UpdateAsync(string table, Dictionary<string, string> query, object payload)
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), BuildUri(table, query));
            request.Content = CreateJsonContent(payload);

            var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
            await EnsureSuccess(response).ConfigureAwait(false);
        }

        public async Task DeleteAsync(string table, Dictionary<string, string> query)
        {
            var response = await _httpClient.DeleteAsync(BuildUri(table, query)).ConfigureAwait(false);
            await EnsureSuccess(response).ConfigureAwait(false);
        }

        private HttpContent CreateJsonContent(object payload)
        {
            var json = JsonSerializer.Serialize(payload, _jsonOptions);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        private static async Task EnsureSuccess(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
            {
                return;
            }

            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            throw new InvalidOperationException($"Supabase REST error {(int)response.StatusCode} ({response.StatusCode}): {body}");
        }

        private static Uri BuildUri(string table, Dictionary<string, string> query = null)
        {
            var baseUrl = SupabaseOptions.Url.TrimEnd('/');
            var path = Uri.EscapeDataString(table);
            var uri = $"{baseUrl}/rest/v1/{path}";

            if (query == null || query.Count == 0)
            {
                return new Uri(uri);
            }

            var queryString = string.Join("&", query.Select(kv =>
                $"{WebUtility.UrlEncode(kv.Key)}={WebUtility.UrlEncode(kv.Value)}"));

            return new Uri($"{uri}?{queryString}");
        }
    }
}
