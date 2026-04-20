SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

IF DB_ID(N'ServiceBitDB') IS NULL
BEGIN
    CREATE DATABASE [ServiceBitDB];
END
GO

USE [ServiceBitDB];
GO

IF OBJECT_ID(N'dbo.[ДвиженияТоваров]', N'U') IS NOT NULL DROP TABLE dbo.[ДвиженияТоваров];
IF OBJECT_ID(N'dbo.[ИсторияЗаказов]', N'U') IS NOT NULL DROP TABLE dbo.[ИсторияЗаказов];
IF OBJECT_ID(N'dbo.[Резервы]', N'U') IS NOT NULL DROP TABLE dbo.[Резервы];
IF OBJECT_ID(N'dbo.[СоставЗаказа]', N'U') IS NOT NULL DROP TABLE dbo.[СоставЗаказа];
IF OBJECT_ID(N'dbo.[Остатки]', N'U') IS NOT NULL DROP TABLE dbo.[Остатки];
IF OBJECT_ID(N'dbo.[Заказы]', N'U') IS NOT NULL DROP TABLE dbo.[Заказы];
IF OBJECT_ID(N'dbo.[Документы]', N'U') IS NOT NULL DROP TABLE dbo.[Документы];
IF OBJECT_ID(N'dbo.[Номенклатура]', N'U') IS NOT NULL DROP TABLE dbo.[Номенклатура];
IF OBJECT_ID(N'dbo.[Клиенты]', N'U') IS NOT NULL DROP TABLE dbo.[Клиенты];
IF OBJECT_ID(N'dbo.[Поставщики]', N'U') IS NOT NULL DROP TABLE dbo.[Поставщики];
IF OBJECT_ID(N'dbo.[ТипыДокументов]', N'U') IS NOT NULL DROP TABLE dbo.[ТипыДокументов];
IF OBJECT_ID(N'dbo.[ТипыЗаказов]', N'U') IS NOT NULL DROP TABLE dbo.[ТипыЗаказов];
IF OBJECT_ID(N'dbo.[ЭтапыЗаказа]', N'U') IS NOT NULL DROP TABLE dbo.[ЭтапыЗаказа];
IF OBJECT_ID(N'dbo.[ТипыКлиентов]', N'U') IS NOT NULL DROP TABLE dbo.[ТипыКлиентов];
IF OBJECT_ID(N'dbo.[СтатусыКлиентов]', N'U') IS NOT NULL DROP TABLE dbo.[СтатусыКлиентов];
IF OBJECT_ID(N'dbo.[ЗоныСклада]', N'U') IS NOT NULL DROP TABLE dbo.[ЗоныСклада];
GO

CREATE TABLE dbo.[СтатусыКлиентов] (
    [ID_Статуса] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.[ТипыКлиентов] (
    [ID_ТипаКлиента] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.[ТипыДокументов] (
    [ID_ТипаДокумента] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.[ТипыЗаказов] (
    [ID_ТипаЗаказа] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.[ЭтапыЗаказа] (
    [ID_Этапа] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(100) NOT NULL,
    [ПорядковыйНомер] INT NOT NULL,
    [Описание] NVARCHAR(255) NULL
);

CREATE TABLE dbo.[ЗоныСклада] (
    [ID_Зоны] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(50) NOT NULL,
    [Описание] NVARCHAR(255) NULL
);

CREATE TABLE dbo.[Поставщики] (
    [ID_Поставщика] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Наименование] NVARCHAR(255) NOT NULL,
    [ИНН] NVARCHAR(12) NULL,
    [КонтактноеЛицо] NVARCHAR(100) NULL,
    [Телефон] NVARCHAR(20) NULL,
    [Email] NVARCHAR(100) NULL,
    [Адрес] NVARCHAR(255) NULL,
    [УсловияПоставки] NVARCHAR(MAX) NULL,
    [УсловияХранения] NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.[Клиенты] (
    [ID_Клиента] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [НаименованиеОрганизации] NVARCHAR(255) NULL,
    [ФИО] NVARCHAR(100) NULL,
    [Телефон] NVARCHAR(20) NOT NULL,
    [Email] NVARCHAR(100) NULL,
    [Адрес] NVARCHAR(255) NULL,
    [ID_ТипаКлиента] INT NOT NULL,
    [ID_Статуса] INT NOT NULL,
    [ДатаРегистрации] DATETIME NULL,
    [Комментарий] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_Клиенты_ТипыКлиентов] FOREIGN KEY ([ID_ТипаКлиента]) REFERENCES dbo.[ТипыКлиентов]([ID_ТипаКлиента]),
    CONSTRAINT [FK_Клиенты_СтатусыКлиентов] FOREIGN KEY ([ID_Статуса]) REFERENCES dbo.[СтатусыКлиентов]([ID_Статуса])
);

CREATE TABLE dbo.[Документы] (
    [ID_Документа] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [НомерДокумента] NVARCHAR(50) NOT NULL,
    [ДатаСоздания] DATETIME NULL,
    [ID_ТипаДокумента] INT NOT NULL,
    [ID_Клиента] INT NOT NULL,
    [СуммаДокумента] DECIMAL(10,2) NULL,
    [Комментарий] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_Документы_ТипыДокументов] FOREIGN KEY ([ID_ТипаДокумента]) REFERENCES dbo.[ТипыДокументов]([ID_ТипаДокумента]),
    CONSTRAINT [FK_Документы_Клиенты] FOREIGN KEY ([ID_Клиента]) REFERENCES dbo.[Клиенты]([ID_Клиента])
);

CREATE TABLE dbo.[Номенклатура] (
    [ID_Запчасти] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Артикул] NVARCHAR(50) NOT NULL,
    [Наименование] NVARCHAR(255) NOT NULL,
    [ЕдиницаИзмерения] NVARCHAR(20) NULL,
    [ЦенаЗакупочная] DECIMAL(10,2) NULL,
    [ЦенаРозничная] DECIMAL(10,2) NULL,
    [МинимальныйОстаток] INT NULL,
    [ID_Поставщика] INT NULL,
    CONSTRAINT [FK_Номенклатура_Поставщики] FOREIGN KEY ([ID_Поставщика]) REFERENCES dbo.[Поставщики]([ID_Поставщика])
);

CREATE TABLE dbo.[Заказы] (
    [ID_Заказа] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [НомерЗаказа] NVARCHAR(50) NOT NULL,
    [ДатаСоздания] DATETIME NULL,
    [ID_Клиента] INT NOT NULL,
    [ID_ТипаЗаказа] INT NOT NULL,
    [ID_ТекущегоЭтапа] INT NOT NULL,
    [ID_ДокументаОснования] INT NULL,
    [ОбщаяСумма] DECIMAL(10,2) NULL,
    [Примечание] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_Заказы_Клиенты] FOREIGN KEY ([ID_Клиента]) REFERENCES dbo.[Клиенты]([ID_Клиента]),
    CONSTRAINT [FK_Заказы_ТипыЗаказов] FOREIGN KEY ([ID_ТипаЗаказа]) REFERENCES dbo.[ТипыЗаказов]([ID_ТипаЗаказа]),
    CONSTRAINT [FK_Заказы_ЭтапыЗаказа] FOREIGN KEY ([ID_ТекущегоЭтапа]) REFERENCES dbo.[ЭтапыЗаказа]([ID_Этапа]),
    CONSTRAINT [FK_Заказы_Документы] FOREIGN KEY ([ID_ДокументаОснования]) REFERENCES dbo.[Документы]([ID_Документа])
);

CREATE TABLE dbo.[Остатки] (
    [ID_Остатка] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ID_Запчасти] INT NOT NULL,
    [ID_Зоны] INT NOT NULL,
    [КоличествоНаличии] INT NOT NULL,
    CONSTRAINT [FK_Остатки_Номенклатура] FOREIGN KEY ([ID_Запчасти]) REFERENCES dbo.[Номенклатура]([ID_Запчасти]),
    CONSTRAINT [FK_Остатки_ЗоныСклада] FOREIGN KEY ([ID_Зоны]) REFERENCES dbo.[ЗоныСклада]([ID_Зоны])
);

CREATE TABLE dbo.[СоставЗаказа] (
    [ID_Состава] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ID_Заказа] INT NOT NULL,
    [ID_Запчасти] INT NOT NULL,
    [Количество] INT NOT NULL,
    [ЦенаФиксация] DECIMAL(10,2) NOT NULL,
    [Сумма] AS (CONVERT(DECIMAL(21,2), [Количество] * [ЦенаФиксация])) PERSISTED,
    CONSTRAINT [FK_СоставЗаказа_Заказы] FOREIGN KEY ([ID_Заказа]) REFERENCES dbo.[Заказы]([ID_Заказа]) ON DELETE CASCADE,
    CONSTRAINT [FK_СоставЗаказа_Номенклатура] FOREIGN KEY ([ID_Запчасти]) REFERENCES dbo.[Номенклатура]([ID_Запчасти])
);

CREATE TABLE dbo.[Резервы] (
    [ID_Резерва] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ID_Заказа] INT NOT NULL,
    [ID_Запчасти] INT NOT NULL,
    [КоличествоРезерв] INT NOT NULL,
    [ID_Зоны] INT NOT NULL,
    [ДатаРезерва] DATETIME NULL,
    CONSTRAINT [FK_Резервы_Заказы] FOREIGN KEY ([ID_Заказа]) REFERENCES dbo.[Заказы]([ID_Заказа]) ON DELETE CASCADE,
    CONSTRAINT [FK_Резервы_Номенклатура] FOREIGN KEY ([ID_Запчасти]) REFERENCES dbo.[Номенклатура]([ID_Запчасти]),
    CONSTRAINT [FK_Резервы_ЗоныСклада] FOREIGN KEY ([ID_Зоны]) REFERENCES dbo.[ЗоныСклада]([ID_Зоны])
);

CREATE TABLE dbo.[ИсторияЗаказов] (
    [ID_Записи] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ID_Заказа] INT NOT NULL,
    [ID_Этапа] INT NOT NULL,
    [ДатаСменыЭтапа] DATETIME NULL,
    [Пользователь] NVARCHAR(100) NULL,
    [Комментарий] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_ИсторияЗаказов_Заказы] FOREIGN KEY ([ID_Заказа]) REFERENCES dbo.[Заказы]([ID_Заказа]) ON DELETE CASCADE,
    CONSTRAINT [FK_ИсторияЗаказов_ЭтапыЗаказа] FOREIGN KEY ([ID_Этапа]) REFERENCES dbo.[ЭтапыЗаказа]([ID_Этапа])
);

CREATE TABLE dbo.[ДвиженияТоваров] (
    [ID_Движения] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ДатаДвижения] DATETIME NULL,
    [ТипДвижения] NVARCHAR(20) NULL,
    [ID_Запчасти] INT NOT NULL,
    [Количество] INT NOT NULL,
    [ID_ЗоныОткуда] INT NULL,
    [ID_ЗоныКуда] INT NULL,
    [ID_Документа] INT NULL,
    [Комментарий] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_ДвиженияТоваров_Номенклатура] FOREIGN KEY ([ID_Запчасти]) REFERENCES dbo.[Номенклатура]([ID_Запчасти]),
    CONSTRAINT [FK_ДвиженияТоваров_ЗоныСклада_Откуда] FOREIGN KEY ([ID_ЗоныОткуда]) REFERENCES dbo.[ЗоныСклада]([ID_Зоны]),
    CONSTRAINT [FK_ДвиженияТоваров_ЗоныСклада_Куда] FOREIGN KEY ([ID_ЗоныКуда]) REFERENCES dbo.[ЗоныСклада]([ID_Зоны]),
    CONSTRAINT [FK_ДвиженияТоваров_Документы] FOREIGN KEY ([ID_Документа]) REFERENCES dbo.[Документы]([ID_Документа])
);
GO

CREATE INDEX [IX_Клиенты_Тип] ON dbo.[Клиенты] ([ID_ТипаКлиента]);
CREATE INDEX [IX_Клиенты_Статус] ON dbo.[Клиенты] ([ID_Статуса]);
CREATE INDEX [IX_Документы_Клиент] ON dbo.[Документы] ([ID_Клиента]);
CREATE INDEX [IX_Заказы_Клиент] ON dbo.[Заказы] ([ID_Клиента]);
CREATE INDEX [IX_Номенклатура_Поставщик] ON dbo.[Номенклатура] ([ID_Поставщика]);
CREATE INDEX [IX_Остатки_Запчасть] ON dbo.[Остатки] ([ID_Запчасти]);
CREATE INDEX [IX_Остатки_Зона] ON dbo.[Остатки] ([ID_Зоны]);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.[СтатусыКлиентов])
BEGIN
    INSERT INTO dbo.[СтатусыКлиентов] ([Наименование]) VALUES
    (N'Новый'),
    (N'Постоянный'),
    (N'VIP');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ТипыКлиентов])
BEGIN
    INSERT INTO dbo.[ТипыКлиентов] ([Наименование]) VALUES
    (N'Физическое лицо'),
    (N'Юридическое лицо');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ТипыДокументов])
BEGIN
    INSERT INTO dbo.[ТипыДокументов] ([Наименование]) VALUES
    (N'Счет'),
    (N'Накладная'),
    (N'Акт');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ТипыЗаказов])
BEGIN
    INSERT INTO dbo.[ТипыЗаказов] ([Наименование]) VALUES
    (N'Ремонт'),
    (N'Продажа'),
    (N'Обслуживание');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ЭтапыЗаказа])
BEGIN
    INSERT INTO dbo.[ЭтапыЗаказа] ([Наименование], [ПорядковыйНомер], [Описание]) VALUES
    (N'Создан', 1, N'Заказ создан в системе'),
    (N'В работе', 2, N'Заказ находится в обработке'),
    (N'Ожидает выдачи', 3, N'Заказ готов к выдаче'),
    (N'Закрыт', 4, N'Заказ завершен');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ЗоныСклада])
BEGIN
    INSERT INTO dbo.[ЗоныСклада] ([Наименование], [Описание]) VALUES
    (N'Приемка', N'Зона поступления товаров'),
    (N'Основной склад', N'Основное место хранения'),
    (N'Выдача', N'Зона выдачи клиентам');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.[Поставщики])
BEGIN
    INSERT INTO dbo.[Поставщики] ([Наименование], [ИНН], [КонтактноеЛицо], [Телефон], [Email], [Адрес], [УсловияПоставки], [УсловияХранения]) VALUES
    (N'ООО ТехСнаб', N'7701234567', N'Павел Смирнов', N'+7 (495) 123-45-67', N'sales@tehsnab.ru', N'г. Москва, ул. Складская, 10', N'Поставка 2-3 дня', N'Температура +5..+25'),
    (N'ИП ДетальПлюс', N'540987654321', N'Анна Волкова', N'+7 (383) 200-10-20', N'info@detalplus.ru', N'г. Новосибирск, ул. Заводская, 5', N'Самовывоз/ТК', N'Сухое помещение');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Номенклатура])
BEGIN
    DECLARE @SupplierA INT = (SELECT TOP 1 [ID_Поставщика] FROM dbo.[Поставщики] WHERE [Наименование] = N'ООО ТехСнаб');
    DECLARE @SupplierB INT = (SELECT TOP 1 [ID_Поставщика] FROM dbo.[Поставщики] WHERE [Наименование] = N'ИП ДетальПлюс');

    INSERT INTO dbo.[Номенклатура] ([Артикул], [Наименование], [ЕдиницаИзмерения], [ЦенаЗакупочная], [ЦенаРозничная], [МинимальныйОстаток], [ID_Поставщика]) VALUES
    (N'BAT-001', N'Аккумулятор 60Ah', N'шт', 4200.00, 5200.00, 5, @SupplierA),
    (N'OIL-5W30', N'Масло моторное 5W-30 4л', N'шт', 1800.00, 2400.00, 10, @SupplierB),
    (N'FLT-110', N'Фильтр воздушный', N'шт', 350.00, 650.00, 15, @SupplierA),
    (N'BRK-220', N'Колодки тормозные передние', N'компл', 1900.00, 2900.00, 8, @SupplierB);
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Клиенты])
BEGIN
    DECLARE @ClientTypePerson INT = (SELECT TOP 1 [ID_ТипаКлиента] FROM dbo.[ТипыКлиентов] WHERE [Наименование] = N'Физическое лицо');
    DECLARE @ClientTypeCompany INT = (SELECT TOP 1 [ID_ТипаКлиента] FROM dbo.[ТипыКлиентов] WHERE [Наименование] = N'Юридическое лицо');
    DECLARE @ClientStatusNew INT = (SELECT TOP 1 [ID_Статуса] FROM dbo.[СтатусыКлиентов] WHERE [Наименование] = N'Новый');
    DECLARE @ClientStatusRegular INT = (SELECT TOP 1 [ID_Статуса] FROM dbo.[СтатусыКлиентов] WHERE [Наименование] = N'Постоянный');

    INSERT INTO dbo.[Клиенты] ([НаименованиеОрганизации], [ФИО], [Телефон], [Email], [Адрес], [ID_ТипаКлиента], [ID_Статуса], [ДатаРегистрации], [Комментарий]) VALUES
    (NULL, N'Иванов Сергей Петрович', N'+7 (900) 123-45-67', N's.ivanov@mail.ru', N'г. Саратов, ул. Ленина, 4', @ClientTypePerson, @ClientStatusRegular, GETDATE(), N'Частый клиент'),
    (N'ООО Альфа Транс', NULL, N'+7 (8452) 55-10-10', N'office@alfatrans.ru', N'г. Саратов, пр-т Кирова, 22', @ClientTypeCompany, @ClientStatusNew, GETDATE(), N'Корпоративный клиент');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Остатки])
BEGIN
    DECLARE @ZoneMain INT = (SELECT TOP 1 [ID_Зоны] FROM dbo.[ЗоныСклада] WHERE [Наименование] = N'Основной склад');
    DECLARE @ZoneIncoming INT = (SELECT TOP 1 [ID_Зоны] FROM dbo.[ЗоныСклада] WHERE [Наименование] = N'Приемка');

    INSERT INTO dbo.[Остатки] ([ID_Запчасти], [ID_Зоны], [КоличествоНаличии])
    SELECT [ID_Запчасти], @ZoneMain, 20 FROM dbo.[Номенклатура];

    INSERT INTO dbo.[Остатки] ([ID_Запчасти], [ID_Зоны], [КоличествоНаличии])
    SELECT TOP 2 [ID_Запчасти], @ZoneIncoming, 5 FROM dbo.[Номенклатура] ORDER BY [ID_Запчасти];
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Документы])
BEGIN
    DECLARE @DocTypeInvoice INT = (SELECT TOP 1 [ID_ТипаДокумента] FROM dbo.[ТипыДокументов] WHERE [Наименование] = N'Счет');
    DECLARE @DocTypeWaybill INT = (SELECT TOP 1 [ID_ТипаДокумента] FROM dbo.[ТипыДокументов] WHERE [Наименование] = N'Накладная');
    DECLARE @ClientA INT = (SELECT TOP 1 [ID_Клиента] FROM dbo.[Клиенты] WHERE [ФИО] = N'Иванов Сергей Петрович');
    DECLARE @ClientB INT = (SELECT TOP 1 [ID_Клиента] FROM dbo.[Клиенты] WHERE [НаименованиеОрганизации] = N'ООО Альфа Транс');

    INSERT INTO dbo.[Документы] ([НомерДокумента], [ДатаСоздания], [ID_ТипаДокумента], [ID_Клиента], [СуммаДокумента], [Комментарий]) VALUES
    (N'DOC-1001', GETDATE(), @DocTypeInvoice, @ClientA, 7600.00, N'Счет на обслуживание'),
    (N'DOC-1002', GETDATE(), @DocTypeWaybill, @ClientB, 12900.00, N'Отгрузка расходников');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Заказы])
BEGIN
    DECLARE @OrderTypeRepair INT = (SELECT TOP 1 [ID_ТипаЗаказа] FROM dbo.[ТипыЗаказов] WHERE [Наименование] = N'Ремонт');
    DECLARE @OrderTypeSale INT = (SELECT TOP 1 [ID_ТипаЗаказа] FROM dbo.[ТипыЗаказов] WHERE [Наименование] = N'Продажа');
    DECLARE @StageWork INT = (SELECT TOP 1 [ID_Этапа] FROM dbo.[ЭтапыЗаказа] WHERE [Наименование] = N'В работе');
    DECLARE @StageReady INT = (SELECT TOP 1 [ID_Этапа] FROM dbo.[ЭтапыЗаказа] WHERE [Наименование] = N'Ожидает выдачи');
    DECLARE @ClientA2 INT = (SELECT TOP 1 [ID_Клиента] FROM dbo.[Клиенты] WHERE [ФИО] = N'Иванов Сергей Петрович');
    DECLARE @ClientB2 INT = (SELECT TOP 1 [ID_Клиента] FROM dbo.[Клиенты] WHERE [НаименованиеОрганизации] = N'ООО Альфа Транс');
    DECLARE @DocA INT = (SELECT TOP 1 [ID_Документа] FROM dbo.[Документы] WHERE [НомерДокумента] = N'DOC-1001');
    DECLARE @DocB INT = (SELECT TOP 1 [ID_Документа] FROM dbo.[Документы] WHERE [НомерДокумента] = N'DOC-1002');

    INSERT INTO dbo.[Заказы] ([НомерЗаказа], [ДатаСоздания], [ID_Клиента], [ID_ТипаЗаказа], [ID_ТекущегоЭтапа], [ID_ДокументаОснования], [ОбщаяСумма], [Примечание]) VALUES
    (N'ORD-2001', GETDATE(), @ClientA2, @OrderTypeRepair, @StageWork, @DocA, 7600.00, N'Замена масла и фильтров'),
    (N'ORD-2002', GETDATE(), @ClientB2, @OrderTypeSale, @StageReady, @DocB, 12900.00, N'Комплект расходников');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[СоставЗаказа])
BEGIN
    DECLARE @Order1 INT = (SELECT TOP 1 [ID_Заказа] FROM dbo.[Заказы] WHERE [НомерЗаказа] = N'ORD-2001');
    DECLARE @Order2 INT = (SELECT TOP 1 [ID_Заказа] FROM dbo.[Заказы] WHERE [НомерЗаказа] = N'ORD-2002');
    DECLARE @PartOil INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'OIL-5W30');
    DECLARE @PartFilter INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'FLT-110');
    DECLARE @PartPads INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'BRK-220');
    DECLARE @PartBat INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'BAT-001');

    INSERT INTO dbo.[СоставЗаказа] ([ID_Заказа], [ID_Запчасти], [Количество], [ЦенаФиксация]) VALUES
    (@Order1, @PartOil, 1, 2400.00),
    (@Order1, @PartFilter, 2, 650.00),
    (@Order2, @PartPads, 2, 2900.00),
    (@Order2, @PartBat, 1, 5200.00);
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ИсторияЗаказов])
BEGIN
    DECLARE @OrderA INT = (SELECT TOP 1 [ID_Заказа] FROM dbo.[Заказы] WHERE [НомерЗаказа] = N'ORD-2001');
    DECLARE @OrderB INT = (SELECT TOP 1 [ID_Заказа] FROM dbo.[Заказы] WHERE [НомерЗаказа] = N'ORD-2002');
    DECLARE @StageCreated INT = (SELECT TOP 1 [ID_Этапа] FROM dbo.[ЭтапыЗаказа] WHERE [Наименование] = N'Создан');
    DECLARE @StageWork2 INT = (SELECT TOP 1 [ID_Этапа] FROM dbo.[ЭтапыЗаказа] WHERE [Наименование] = N'В работе');
    DECLARE @StageReady2 INT = (SELECT TOP 1 [ID_Этапа] FROM dbo.[ЭтапыЗаказа] WHERE [Наименование] = N'Ожидает выдачи');

    INSERT INTO dbo.[ИсторияЗаказов] ([ID_Заказа], [ID_Этапа], [ДатаСменыЭтапа], [Пользователь], [Комментарий]) VALUES
    (@OrderA, @StageCreated, DATEADD(HOUR, -5, GETDATE()), N'admin', N'Заказ создан'),
    (@OrderA, @StageWork2, DATEADD(HOUR, -2, GETDATE()), N'engineer', N'Начата работа'),
    (@OrderB, @StageCreated, DATEADD(HOUR, -6, GETDATE()), N'admin', N'Заказ создан'),
    (@OrderB, @StageReady2, DATEADD(HOUR, -1, GETDATE()), N'manager', N'Подготовлен к выдаче');
END

IF NOT EXISTS (SELECT 1 FROM dbo.[Резервы])
BEGIN
    DECLARE @ZoneMain2 INT = (SELECT TOP 1 [ID_Зоны] FROM dbo.[ЗоныСклада] WHERE [Наименование] = N'Основной склад');
    DECLARE @OrderA2 INT = (SELECT TOP 1 [ID_Заказа] FROM dbo.[Заказы] WHERE [НомерЗаказа] = N'ORD-2001');
    DECLARE @OrderB2 INT = (SELECT TOP 1 [ID_Заказа] FROM dbo.[Заказы] WHERE [НомерЗаказа] = N'ORD-2002');
    DECLARE @PartOil2 INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'OIL-5W30');
    DECLARE @PartPads2 INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'BRK-220');

    INSERT INTO dbo.[Резервы] ([ID_Заказа], [ID_Запчасти], [КоличествоРезерв], [ID_Зоны], [ДатаРезерва]) VALUES
    (@OrderA2, @PartOil2, 1, @ZoneMain2, GETDATE()),
    (@OrderB2, @PartPads2, 2, @ZoneMain2, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.[ДвиженияТоваров])
BEGIN
    DECLARE @ZoneIncoming2 INT = (SELECT TOP 1 [ID_Зоны] FROM dbo.[ЗоныСклада] WHERE [Наименование] = N'Приемка');
    DECLARE @ZoneMain3 INT = (SELECT TOP 1 [ID_Зоны] FROM dbo.[ЗоныСклада] WHERE [Наименование] = N'Основной склад');
    DECLARE @ZoneOut INT = (SELECT TOP 1 [ID_Зоны] FROM dbo.[ЗоныСклада] WHERE [Наименование] = N'Выдача');
    DECLARE @PartBat2 INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'BAT-001');
    DECLARE @PartFilter2 INT = (SELECT TOP 1 [ID_Запчасти] FROM dbo.[Номенклатура] WHERE [Артикул] = N'FLT-110');
    DECLARE @DocA2 INT = (SELECT TOP 1 [ID_Документа] FROM dbo.[Документы] WHERE [НомерДокумента] = N'DOC-1001');

    INSERT INTO dbo.[ДвиженияТоваров] ([ДатаДвижения], [ТипДвижения], [ID_Запчасти], [Количество], [ID_ЗоныОткуда], [ID_ЗоныКуда], [ID_Документа], [Комментарий]) VALUES
    (DATEADD(HOUR, -8, GETDATE()), N'Поступление', @PartBat2, 10, NULL, @ZoneIncoming2, @DocA2, N'Первичная поставка'),
    (DATEADD(HOUR, -7, GETDATE()), N'Перемещение', @PartBat2, 5, @ZoneIncoming2, @ZoneMain3, @DocA2, N'Перемещение на основной склад'),
    (DATEADD(HOUR, -4, GETDATE()), N'Списание', @PartFilter2, 2, @ZoneMain3, @ZoneOut, @DocA2, N'Выдача по заказу');
END
GO
