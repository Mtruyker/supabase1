using ServiceCenter._0000;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceCenter.Services
{
    internal sealed class ClientsSupabaseService
    {
        private readonly SupabaseRestClient _api = new SupabaseRestClient();

        public List<Клиенты> GetClients(string search = null)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_Клиента.asc"
            };

            if (!string.IsNullOrWhiteSpace(search))
            {
                var clean = search.Trim().Replace(",", " ").Replace("(", " ").Replace(")", " ");
                query["or"] = $"(ФИО.ilike.*{clean}*,Телефон.ilike.*{clean}*,Email.ilike.*{clean}*,НаименованиеОрганизации.ilike.*{clean}*)";
            }

            var clients = _api.GetListAsync<Клиенты>("Клиенты", query).GetAwaiter().GetResult();
            var types = GetClientTypes();
            var statuses = GetClientStatuses();

            var typesById = types.ToDictionary(x => x.ID_ТипаКлиента, x => x);
            var statusesById = statuses.ToDictionary(x => x.ID_Статуса, x => x);

            foreach (var client in clients)
            {
                client.ТипыКлиентов = typesById.ContainsKey(client.ID_ТипаКлиента)
                    ? typesById[client.ID_ТипаКлиента]
                    : null;
                client.СтатусыКлиентов = statusesById.ContainsKey(client.ID_Статуса)
                    ? statusesById[client.ID_Статуса]
                    : null;
            }

            return clients;
        }

        public List<ТипыКлиентов> GetClientTypes()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_ТипаКлиента.asc"
            };

            return _api.GetListAsync<ТипыКлиентов>("ТипыКлиентов", query).GetAwaiter().GetResult();
        }

        public List<СтатусыКлиентов> GetClientStatuses()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_Статуса.asc"
            };

            return _api.GetListAsync<СтатусыКлиентов>("СтатусыКлиентов", query).GetAwaiter().GetResult();
        }

        public Клиенты CreateClient(Клиенты client)
        {
            var payload = new ClientWriteModel(client);
            return _api.InsertAsync<Клиенты>("Клиенты", payload).GetAwaiter().GetResult();
        }

        public void UpdateClient(Клиенты client)
        {
            var query = new Dictionary<string, string>
            {
                ["ID_Клиента"] = $"eq.{client.ID_Клиента}"
            };

            var payload = new ClientWriteModel(client);
            _api.UpdateAsync("Клиенты", query, payload).GetAwaiter().GetResult();
        }

        public bool HasOrders(int clientId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "ID_Заказа",
                ["ID_Клиента"] = $"eq.{clientId}",
                ["limit"] = "1"
            };

            var orders = _api.GetListAsync<Заказы>("Заказы", query).GetAwaiter().GetResult();
            return orders.Any();
        }

        public void DeleteClient(int clientId)
        {
            var query = new Dictionary<string, string>
            {
                ["ID_Клиента"] = $"eq.{clientId}"
            };

            _api.DeleteAsync("Клиенты", query).GetAwaiter().GetResult();
        }

        public bool Ping()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "ID_Клиента",
                ["limit"] = "1"
            };

            _api.GetListAsync<Клиенты>("Клиенты", query).GetAwaiter().GetResult();
            return true;
        }

        private sealed class ClientWriteModel
        {
            public ClientWriteModel(Клиенты client)
            {
                НаименованиеОрганизации = client.НаименованиеОрганизации;
                ФИО = client.ФИО;
                Телефон = client.Телефон;
                Email = client.Email;
                Адрес = client.Адрес;
                ID_ТипаКлиента = client.ID_ТипаКлиента;
                ID_Статуса = client.ID_Статуса;
                ДатаРегистрации = client.ДатаРегистрации;
                Комментарий = client.Комментарий;
            }

            public string НаименованиеОрганизации { get; }
            public string ФИО { get; }
            public string Телефон { get; }
            public string Email { get; }
            public string Адрес { get; }
            public int ID_ТипаКлиента { get; }
            public int ID_Статуса { get; }
            public DateTime? ДатаРегистрации { get; }
            public string Комментарий { get; }
        }
    }
}
