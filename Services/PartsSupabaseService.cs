using ServiceCenter._0000;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceCenter.Services
{
    internal sealed class PartsSupabaseService
    {
        private readonly SupabaseRestClient _api = new SupabaseRestClient();

        public List<Номенклатура> GetParts()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "Наименование.asc"
            };

            var parts = _api.GetListAsync<Номенклатура>("Номенклатура", query).GetAwaiter().GetResult();
            var suppliers = GetSuppliers().ToDictionary(s => s.ID_Поставщика, s => s);

            foreach (var part in parts)
            {
                if (part.ID_Поставщика.HasValue && suppliers.ContainsKey(part.ID_Поставщика.Value))
                {
                    part.Поставщики = suppliers[part.ID_Поставщика.Value];
                }
            }

            return parts;
        }

        public List<Поставщики> GetSuppliers()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "Наименование.asc"
            };

            return _api.GetListAsync<Поставщики>("Поставщики", query).GetAwaiter().GetResult();
        }

        public List<ЗоныСклада> GetZones()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["order"] = "ID_Зоны.asc"
            };

            return _api.GetListAsync<ЗоныСклада>("ЗоныСклада", query).GetAwaiter().GetResult();
        }

        public List<Остатки> GetStocks()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*"
            };

            return _api.GetListAsync<Остатки>("Остатки", query).GetAwaiter().GetResult();
        }

        public Номенклатура CreatePart(Номенклатура part, int addStock, int? supplierId)
        {
            if (supplierId.HasValue && supplierId.Value > 0)
            {
                part.ID_Поставщика = supplierId;
            }

            var payload = new PartWriteModel(part);
            var created = _api.InsertAsync<Номенклатура>("Номенклатура", payload).GetAwaiter().GetResult();
            if (created == null)
            {
                throw new InvalidOperationException("Не удалось создать запчасть.");
            }

            var zoneId = EnsureMainZone();
            _api.InsertAsync<Остатки>("Остатки", new
            {
                ID_Запчасти = created.ID_Запчасти,
                ID_Зоны = zoneId,
                КоличествоНаличии = Math.Max(0, addStock)
            }).GetAwaiter().GetResult();

            return created;
        }

        public void UpdatePart(Номенклатура part, int addStock, int? supplierId)
        {
            if (supplierId.HasValue && supplierId.Value > 0)
            {
                part.ID_Поставщика = supplierId;
            }

            var query = new Dictionary<string, string>
            {
                ["ID_Запчасти"] = $"eq.{part.ID_Запчасти}"
            };

            var payload = new PartWriteModel(part);
            _api.UpdateAsync("Номенклатура", query, payload).GetAwaiter().GetResult();

            if (addStock <= 0)
            {
                return;
            }

            var stockQuery = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["ID_Запчасти"] = $"eq.{part.ID_Запчасти}",
                ["order"] = "ID_Остатка.asc"
            };
            var stocks = _api.GetListAsync<Остатки>("Остатки", stockQuery).GetAwaiter().GetResult();

            if (stocks.Count > 0)
            {
                var stock = stocks[0];
                var updateQuery = new Dictionary<string, string>
                {
                    ["ID_Остатка"] = $"eq.{stock.ID_Остатка}"
                };
                _api.UpdateAsync("Остатки", updateQuery, new { КоличествоНаличии = stock.КоличествоНаличии + addStock })
                    .GetAwaiter().GetResult();
            }
            else
            {
                var zoneId = EnsureMainZone();
                _api.InsertAsync<Остатки>("Остатки", new
                {
                    ID_Запчасти = part.ID_Запчасти,
                    ID_Зоны = zoneId,
                    КоличествоНаличии = addStock
                }).GetAwaiter().GetResult();
            }
        }

        public int GetCurrentStock(int partId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "ID_Остатка,КоличествоНаличии",
                ["ID_Запчасти"] = $"eq.{partId}"
            };
            var stocks = _api.GetListAsync<Остатки>("Остатки", query).GetAwaiter().GetResult();
            return stocks.Sum(s => s.КоличествоНаличии);
        }

        public bool PartArticleExists(string article, int? excludePartId = null)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "ID_Запчасти,Артикул",
                ["Артикул"] = $"ilike.{article}"
            };

            var items = _api.GetListAsync<Номенклатура>("Номенклатура", query).GetAwaiter().GetResult();
            if (excludePartId.HasValue)
            {
                items = items.Where(x => x.ID_Запчасти != excludePartId.Value).ToList();
            }

            return items.Any(x => string.Equals(x.Артикул, article, StringComparison.OrdinalIgnoreCase));
        }

        public bool IsPartUsedInOrders(int partId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "ID_Состава",
                ["ID_Запчасти"] = $"eq.{partId}",
                ["limit"] = "1"
            };

            var items = _api.GetListAsync<СоставЗаказа>("СоставЗаказа", query).GetAwaiter().GetResult();
            return items.Any();
        }

        public void DeletePart(int partId)
        {
            if (IsPartUsedInOrders(partId))
            {
                throw new InvalidOperationException("Нельзя удалить запчасть, которая используется в заказах");
            }

            var stockQuery = new Dictionary<string, string> { ["ID_Запчасти"] = $"eq.{partId}" };
            _api.DeleteAsync("Остатки", stockQuery).GetAwaiter().GetResult();

            var movementQuery = new Dictionary<string, string> { ["ID_Запчасти"] = $"eq.{partId}" };
            _api.DeleteAsync("ДвиженияТоваров", movementQuery).GetAwaiter().GetResult();

            var partQuery = new Dictionary<string, string> { ["ID_Запчасти"] = $"eq.{partId}" };
            _api.DeleteAsync("Номенклатура", partQuery).GetAwaiter().GetResult();
        }

        public List<Номенклатура> GetSupplierParts(int supplierId)
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["ID_Поставщика"] = $"eq.{supplierId}",
                ["order"] = "Наименование.asc"
            };

            return _api.GetListAsync<Номенклатура>("Номенклатура", query).GetAwaiter().GetResult();
        }

        private int EnsureMainZone()
        {
            var query = new Dictionary<string, string>
            {
                ["select"] = "*",
                ["Наименование"] = "eq.Основной склад",
                ["limit"] = "1"
            };

            var zone = _api.GetListAsync<ЗоныСклада>("ЗоныСклада", query).GetAwaiter().GetResult().FirstOrDefault();
            if (zone != null)
            {
                return zone.ID_Зоны;
            }

            var created = _api.InsertAsync<ЗоныСклада>("ЗоныСклада", new
            {
                Наименование = "Основной склад",
                Описание = "Автоматически созданная зона"
            }).GetAwaiter().GetResult();

            if (created == null)
            {
                throw new InvalidOperationException("Не удалось создать основную зону склада.");
            }

            return created.ID_Зоны;
        }

        private sealed class PartWriteModel
        {
            public PartWriteModel(Номенклатура part)
            {
                Артикул = part.Артикул;
                Наименование = part.Наименование;
                ЕдиницаИзмерения = part.ЕдиницаИзмерения;
                ЦенаЗакупочная = part.ЦенаЗакупочная;
                ЦенаРозничная = part.ЦенаРозничная;
                МинимальныйОстаток = part.МинимальныйОстаток;
                ID_Поставщика = part.ID_Поставщика;
            }

            public string Артикул { get; }
            public string Наименование { get; }
            public string ЕдиницаИзмерения { get; }
            public decimal? ЦенаЗакупочная { get; }
            public decimal? ЦенаРозничная { get; }
            public int? МинимальныйОстаток { get; }
            public int? ID_Поставщика { get; }
        }
    }
}
