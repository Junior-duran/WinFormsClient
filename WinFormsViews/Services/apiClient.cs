using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WinFormsViews.Models;
using System.Net.Http;

namespace WinFormsViews.Services
{
    public class apiClient
    {

        private static readonly HttpClient http = new HttpClient();
        private readonly string _emailBase;      // ej: http://localhost:8081
        private readonly string _notiBase;       // ej: http://localhost:8082
        private static readonly JsonSerializerOptions jsonOpts =
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public apiClient(string emailBaseUrl, string notificationBaseUrl)
        {
            _emailBase = emailBaseUrl.TrimEnd('/');
            _notiBase = notificationBaseUrl.TrimEnd('/');
        }

        // 1) Enviar correo (EmailService)
        public async Task SendAppointmentEmailAsync(CitaEmailRequest req)
        {
            var url = $"{_emailBase}/api/v1/email/send";
            using var content = new StringContent(JsonSerializer.Serialize(req, jsonOpts), Encoding.UTF8, "application/json");
            var resp = await http.PostAsync(url, content);
            resp.EnsureSuccessStatusCode();
        }

        // 2) Obtener notificaciones (NotificationService)
        public async Task<List<NotificationDto>> GetNotificationsAsync(string userId)
        {
            var url = $"{_notiBase}/api/notifications?userId={Uri.EscapeDataString(userId)}";
            var data = await http.GetFromJsonAsync<List<NotificationDto>>(url, jsonOpts);
            return data ?? new List<NotificationDto>();
        }

        // 3) Marcar como leída
        public async Task MarkAsReadAsync(long id)
        {
            var url = $"{_notiBase}/api/notifications/{id}/mark-read";
            var resp = await http.PostAsync(url, null);
            resp.EnsureSuccessStatusCode();
        }

        // 4) Eliminar notificación (opcional)
        public async Task DeleteNotificationAsync(long id)
        {
            var url = $"{_notiBase}/api/notifications/{id}";
            var resp = await http.DeleteAsync(url);
            resp.EnsureSuccessStatusCode();
        }
    }
}

