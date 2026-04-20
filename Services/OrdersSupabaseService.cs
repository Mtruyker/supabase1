using ServiceCenter._0000;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceCenter.Services
{
    public sealed class OrdersSupabaseService
    {
        private readonly SupabaseRestClient _api = new SupabaseRestClient();

        public List<ЭтапыЗаказа> GetOrderStages()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ПорядковыйНомер.asc"
            };

            return _api.GetListAsync<ЭтапыЗаказа>("ЭтапыЗаказа", query).GetAwaiter().GetResult();
        }

        public List<ТипыЗаказов> GetOrderTypes()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_ТипаЗаказа.asc"
            };

            return _api.GetListAsync<ТипыЗаказов>("ТипыЗаказов", query).GetAwaiter().GetResult();
        }

        public List<Клиенты> GetClients()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_Клиента.asc"
            };

            return _api.GetListAsync<Клиенты>("Клиенты", query).GetAwaiter().GetResult();
        }

        public List<Заказы> GetOrders()
        {
            var ordersQuery = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_Заказа.asc"
            };

            var orders = _api.GetListAsync<Заказы>("Заказы", ordersQuery).GetAwaiter().GetResult();
            var clients = GetClients().ToDictionary(c => c.ID_Клиента, c => c);
            var types = GetOrderTypes().ToDictionary(t => t.ID_ТипаЗаказа, t => t);
            var stages = GetOrderStages().ToDictionary(s => s.ID_Этапа, s => s);

            foreach (var order in orders)
            {
                order.Клиенты = clients.ContainsKey(order.ID_Клиента) ? clients[order.ID_Клиента] : null;
                order.ТипыЗаказов = types.ContainsKey(order.ID_ТипаЗаказа) ? types[order.ID_ТипаЗаказа] : null;
                order.ЭтапыЗаказа = stages.ContainsKey(order.ID_ТекущегоЭтапа) ? stages[order.ID_ТекущегоЭтапа] : null;
            }

            return orders;
        }

        public Заказы GetOrderById(int orderId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["ID_Заказа"] = $"eq.{orderId}",
                ["limit"] = "1"
            };

            var order = _api.GetListAsync<Заказы>("Заказы", query).GetAwaiter().GetResult().FirstOrDefault();
            if (order == null)
            {
                return null;
            }

            var clients = GetClients().ToDictionary(c => c.ID_Клиента, c => c);
            var types = GetOrderTypes().ToDictionary(t => t.ID_ТипаЗаказа, t => t);
            var stages = GetOrderStages().ToDictionary(s => s.ID_Этапа, s => s);

            order.Клиенты = clients.ContainsKey(order.ID_Клиента) ? clients[order.ID_Клиента] : null;
            order.ТипыЗаказов = types.ContainsKey(order.ID_ТипаЗаказа) ? types[order.ID_ТипаЗаказа] : null;
            order.ЭтапыЗаказа = stages.ContainsKey(order.ID_ТекущегоЭтапа) ? stages[order.ID_ТекущегоЭтапа] : null;

            return order;
        }

        public List<СоставЗаказа> GetOrderItems(int orderId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["ID_Заказа"] = $"eq.{orderId}",
                ["order"] = "ID_Состава.asc"
            };

            var items = _api.GetListAsync<СоставЗаказа>("СоставЗаказа", query).GetAwaiter().GetResult();
            var partIds = items.Select(i => i.ID_Запчасти).Distinct().ToList();
            var parts = GetPartsByIds(partIds).ToDictionary(p => p.ID_Запчасти, p => p);

            foreach (var item in items)
            {
                item.Номенклатура = parts.ContainsKey(item.ID_Запчасти) ? parts[item.ID_Запчасти] : null;
            }

            return items;
        }

        public List<PartStockInfo> GetPartsWithStock()
        {
            var partsQuery = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "Наименование.asc"
            };

            var suppliersQuery = new Dictionary<string, string>
            {
                ["select"] = "*"
            };

            var stocksQuery = new Dictionary<string, string>
            {
                ["select"] = "*"
            };

            var parts = _api.GetListAsync<Номенклатура>("Номенклатура", partsQuery).GetAwaiter().GetResult();
            var suppliers = _api.GetListAsync<Поставщики>("Поставщики", suppliersQuery).GetAwaiter().GetResult();
            var stocks = _api.GetListAsync<Остатки>("Остатки", stocksQuery).GetAwaiter().GetResult();

            var supplierById = suppliers.ToDictionary(s => s.ID_Поставщика, s => s);
            var stockByPart = stocks.GroupBy(s => s.ID_Запчасти).ToDictionary(g => g.Key, g => g.Sum(x => x.КоличествоНаличии));

            var result = new List<PartStockInfo>();
            foreach (var part in parts)
            {
                var supplierName = "Не указан";
                if (part.ID_Поставщика.HasValue && supplierById.ContainsKey(part.ID_Поставщика.Value))
                {
                    supplierName = supplierById[part.ID_Поставщика.Value].Наименование;
                }

                result.Add(new PartStockInfo
                {
                    Part = part,
                    SupplierName = supplierName,
                    SupplierId = part.ID_Поставщика ?? 0,
                    Stock = stockByPart.ContainsKey(part.ID_Запчасти) ? stockByPart[part.ID_Запчасти] : 0
                });
            }

            return result;
        }

        public int GetAvailableStock(int partId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "ID_Остатка,ID_Запчасти,КоличествоНаличии",
                ["ID_Запчасти"] = $"eq.{partId}"
            };

            var stocks = _api.GetListAsync<Остатки>("Остатки", query).GetAwaiter().GetResult();
            return stocks.Sum(s => s.КоличествоНаличии);
        }

        public Заказы CreateOrder(Заказы order, List<OrderItemInput> items)
        {
            var payload = new OrderWriteModel(order);
            var created = _api.InsertAsync<Заказы>("Заказы", payload).GetAwaiter().GetResult();
            if (created == null)
            {
                throw new InvalidOperationException("Не удалось создать заказ");
            }

            foreach (var item in items)
            {
                var itemPayload = new OrderItemWriteModel
                {
                    ID_Заказа = created.ID_Заказа,
                    ID_Запчасти = item.ID_Запчасти,
                    Количество = item.Количество,
                    ЦенаФиксация = item.Цена
                };

                _api.InsertAsync<СоставЗаказа>("СоставЗаказа", itemPayload).GetAwaiter().GetResult();
                WriteOffStock(item.ID_Запчасти, item.Количество);
            }

            return created;
        }

        public void UpdateOrder(Заказы order, List<OrderItemInput> items)
        {
            var query = new Dictionary<string, string>
            {
                ["ID_Заказа"] = $"eq.{order.ID_Заказа}"
            };

            var payload = new OrderWriteModel(order);
            _api.UpdateAsync("Заказы", query, payload).GetAwaiter().GetResult();

            var deleteItemsQuery = new Dictionary<string, string>
            {
                ["ID_Заказа"] = $"eq.{order.ID_Заказа}"
            };
            _api.DeleteAsync("СоставЗаказа", deleteItemsQuery).GetAwaiter().GetResult();

            foreach (var item in items)
            {
                var itemPayload = new OrderItemWriteModel
                {
                    ID_Заказа = order.ID_Заказа,
                    ID_Запчасти = item.ID_Запчасти,
                    Количество = item.Количество,
                    ЦенаФиксация = item.Цена
                };

                _api.InsertAsync<СоставЗаказа>("СоставЗаказа", itemPayload).GetAwaiter().GetResult();
            }
        }

        public void DeleteOrder(int orderId)
        {
            var itemQuery = new Dictionary<string, string>
            {
                ["ID_Заказа"] = $"eq.{orderId}"
            };
            _api.DeleteAsync("СоставЗаказа", itemQuery).GetAwaiter().GetResult();

            var orderQuery = new Dictionary<string, string>
            {
                ["ID_Заказа"] = $"eq.{orderId}"
            };
            _api.DeleteAsync("Заказы", orderQuery).GetAwaiter().GetResult();
        }

        private void WriteOffStock(int partId, int quantity)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["ID_Запчасти"] = $"eq.{partId}",
                ["КоличествоНаличии"] = "gt.0",
                ["order"] = "ID_Остатка.asc"
            };

            var stocks = _api.GetListAsync<Остатки>("Остатки", query).GetAwaiter().GetResult();
            var total = stocks.Sum(s => s.КоличествоНаличии);
            if (total < quantity)
            {
                throw new InvalidOperationException($"Недостаточно товара на складе. Доступно: {total}, требуется: {quantity}");
            }

            var left = quantity;
            foreach (var stock in stocks)
            {
                if (left <= 0)
                {
                    break;
                }

                var writeOff = Math.Min(stock.КоличествоНаличии, left);
                var newQty = stock.КоличествоНаличии - writeOff;

                var stockQuery = new Dictionary<string, string>
                {
                    ["ID_Остатка"] = $"eq.{stock.ID_Остатка}"
                };

                _api.UpdateAsync("Остатки", stockQuery, new { КоличествоНаличии = newQty }).GetAwaiter().GetResult();
                left -= writeOff;
            }
        }

        private List<Номенклатура> GetPartsByIds(List<int> partIds)
        {
            if (partIds == null || partIds.Count == 0)
            {
                return new List<Номенклатура>();
            }

            var ids = string.Join(",", partIds);
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["ID_Запчасти"] = $"in.({ids})"
            };

            return _api.GetListAsync<Номенклатура>("Номенклатура", query).GetAwaiter().GetResult();
        }

        private sealed class OrderWriteModel
        {
            public OrderWriteModel(Заказы order)
            {
                НомерЗаказа = order.НомерЗаказа;
                ДатаСоздания = order.ДатаСоздания;
                ID_Клиента = order.ID_Клиента;
                ID_ТипаЗаказа = order.ID_ТипаЗаказа;
                ID_ТекущегоЭтапа = order.ID_ТекущегоЭтапа;
                ID_ДокументаОснования = order.ID_ДокументаОснования;
                ОбщаяСумма = order.ОбщаяСумма;
                Примечание = order.Примечание;
            }

            public string НомерЗаказа { get; }
            public DateTime? ДатаСоздания { get; }
            public int ID_Клиента { get; }
            public int ID_ТипаЗаказа { get; }
            public int ID_ТекущегоЭтапа { get; }
            public int? ID_ДокументаОснования { get; }
            public decimal? ОбщаяСумма { get; }
            public string Примечание { get; }
        }

        private sealed class OrderItemWriteModel
        {
            public int ID_Заказа { get; set; }
            public int ID_Запчасти { get; set; }
            public int Количество { get; set; }
            public decimal ЦенаФиксация { get; set; }
        }
    }

    public sealed class OrderItemInput
    {
        public int ID_Запчасти { get; set; }
        public int Количество { get; set; }
        public decimal Цена { get; set; }
    }

    public sealed class PartStockInfo
    {
        public Номенклатура Part { get; set; }
        public string SupplierName { get; set; }
        public int SupplierId { get; set; }
        public int Stock { get; set; }
    }
}
