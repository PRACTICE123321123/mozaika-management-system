USE [Mozaika_Suslin]
GO
/****** Object:  Table [dbo].[Заявки]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Заявки](
	[id_заявки] [int] IDENTITY(1,1) NOT NULL,
	[id_партнера] [int] NOT NULL,
	[id_сотрудника] [int] NOT NULL,
	[дата_создания] [datetime] NOT NULL,
	[статус] [nvarchar](50) NOT NULL,
	[общая_стоимость] [decimal](15, 2) NOT NULL,
	[дата_предоплаты] [date] NULL,
	[дата_полной_оплаты] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[id_заявки] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[История_продаж]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[История_продаж](
	[id_записи] [int] IDENTITY(1,1) NOT NULL,
	[id_партнера] [int] NOT NULL,
	[дата_продажи] [date] NOT NULL,
	[объём_продаж] [decimal](15, 2) NOT NULL,
	[сумма_продажи] [decimal](15, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_записи] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Материалы]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Материалы](
	[id_материала] [int] IDENTITY(1,1) NOT NULL,
	[id_поставщика] [int] NOT NULL,
	[наименование] [nvarchar](255) NOT NULL,
	[единица_измерения] [nvarchar](20) NOT NULL,
	[стоимость] [decimal](10, 2) NOT NULL,
	[количество_на_складе] [int] NOT NULL,
	[минимальный_остаток] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_материала] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Партнеры]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Партнеры](
	[id_партнера] [int] IDENTITY(1,1) NOT NULL,
	[наименование_компании] [nvarchar](255) NOT NULL,
	[юридический_адрес] [ntext] NOT NULL,
	[инн] [nvarchar](12) NOT NULL,
	[фио_директора] [nvarchar](255) NOT NULL,
	[телефон] [nvarchar](20) NOT NULL,
	[email] [nvarchar](100) NOT NULL,
	[рейтинг] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[id_партнера] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[инн] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Пользователи]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Пользователи](
	[id_пользователя] [int] IDENTITY(1,1) NOT NULL,
	[фио] [nvarchar](255) NOT NULL,
	[электронная_почта] [nvarchar](100) NOT NULL,
	[роль] [nvarchar](50) NOT NULL,
	[пароль] [nvarchar](255) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_пользователя] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[электронная_почта] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Поставщики]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Поставщики](
	[id_поставщика] [int] IDENTITY(1,1) NOT NULL,
	[наименование] [nvarchar](255) NOT NULL,
	[инн] [nvarchar](12) NOT NULL,
	[контактные_данные] [ntext] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_поставщика] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[инн] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Продукция]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Продукция](
	[id_продукции] [int] IDENTITY(1,1) NOT NULL,
	[артикул] [nvarchar](50) NOT NULL,
	[наименование] [nvarchar](255) NOT NULL,
	[минимальная_стоимость] [decimal](10, 2) NOT NULL,
	[себестоимость] [decimal](10, 2) NOT NULL,
	[количество_на_складе] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_продукции] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[артикул] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Роли]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Роли](
	[id_роли] [int] IDENTITY(1,1) NOT NULL,
	[наименование_роли] [nvarchar](50) NOT NULL,
	[описание_роли] [ntext] NULL,
PRIMARY KEY CLUSTERED 
(
	[id_роли] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[наименование_роли] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Состав_заявки]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Состав_заявки](
	[id_записи] [int] IDENTITY(1,1) NOT NULL,
	[id_заявки] [int] NOT NULL,
	[id_продукции] [int] NOT NULL,
	[количество] [int] NOT NULL,
	[стоимость_единицы] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_записи] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Сотрудники]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Сотрудники](
	[id_сотрудника] [int] IDENTITY(1,1) NOT NULL,
	[id_пользователя] [int] NOT NULL,
	[фио] [nvarchar](255) NOT NULL,
	[должность] [nvarchar](100) NOT NULL,
	[телефон] [nvarchar](20) NULL,
	[банковские_реквизиты] [nvarchar](255) NULL,
	[дата_приёма] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_сотрудника] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Спецификация_продукции]    Script Date: 19.11.2025 10:45:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Спецификация_продукции](
	[id_спецификации] [int] IDENTITY(1,1) NOT NULL,
	[id_продукции] [int] NOT NULL,
	[id_материала] [int] NOT NULL,
	[норма_расхода] [decimal](10, 2) NOT NULL,
	[единица_измерения] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id_спецификации] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Заявки] ADD  DEFAULT (getdate()) FOR [дата_создания]
GO
ALTER TABLE [dbo].[Заявки] ADD  DEFAULT ('Новая') FOR [статус]
GO
ALTER TABLE [dbo].[Материалы] ADD  DEFAULT ((0)) FOR [количество_на_складе]
GO
ALTER TABLE [dbo].[Материалы] ADD  DEFAULT ((10)) FOR [минимальный_остаток]
GO
ALTER TABLE [dbo].[Партнеры] ADD  DEFAULT ('Стандартный') FOR [рейтинг]
GO
ALTER TABLE [dbo].[Пользователи] ADD  DEFAULT ('') FOR [пароль]
GO
ALTER TABLE [dbo].[Продукция] ADD  DEFAULT ((0)) FOR [количество_на_складе]
GO
ALTER TABLE [dbo].[Заявки]  WITH CHECK ADD FOREIGN KEY([id_партнера])
REFERENCES [dbo].[Партнеры] ([id_партнера])
GO
ALTER TABLE [dbo].[Заявки]  WITH CHECK ADD FOREIGN KEY([id_сотрудника])
REFERENCES [dbo].[Сотрудники] ([id_сотрудника])
GO
ALTER TABLE [dbo].[История_продаж]  WITH CHECK ADD FOREIGN KEY([id_партнера])
REFERENCES [dbo].[Партнеры] ([id_партнера])
GO
ALTER TABLE [dbo].[Материалы]  WITH CHECK ADD FOREIGN KEY([id_поставщика])
REFERENCES [dbo].[Поставщики] ([id_поставщика])
GO
ALTER TABLE [dbo].[Состав_заявки]  WITH CHECK ADD FOREIGN KEY([id_заявки])
REFERENCES [dbo].[Заявки] ([id_заявки])
GO
ALTER TABLE [dbo].[Состав_заявки]  WITH CHECK ADD FOREIGN KEY([id_продукции])
REFERENCES [dbo].[Продукция] ([id_продукции])
GO
ALTER TABLE [dbo].[Сотрудники]  WITH CHECK ADD FOREIGN KEY([id_пользователя])
REFERENCES [dbo].[Пользователи] ([id_пользователя])
GO
ALTER TABLE [dbo].[Спецификация_продукции]  WITH CHECK ADD FOREIGN KEY([id_материала])
REFERENCES [dbo].[Материалы] ([id_материала])
GO
ALTER TABLE [dbo].[Спецификация_продукции]  WITH CHECK ADD FOREIGN KEY([id_продукции])
REFERENCES [dbo].[Продукция] ([id_продукции])
GO
ALTER TABLE [dbo].[Заявки]  WITH CHECK ADD  CONSTRAINT [chk_даты_оплаты] CHECK  (([дата_предоплаты] IS NULL OR [дата_полной_оплаты] IS NULL OR [дата_полной_оплаты]>=[дата_предоплаты]))
GO
ALTER TABLE [dbo].[Заявки] CHECK CONSTRAINT [chk_даты_оплаты]
GO
ALTER TABLE [dbo].[Заявки]  WITH CHECK ADD  CONSTRAINT [chk_статус_заявки] CHECK  (([статус]='Отменена' OR [статус]='Отгружено' OR [статус]='Готово' OR [статус]='В производстве' OR [статус]='Оплачена' OR [статус]='Ожидает предоплаты' OR [статус]='В обработке' OR [статус]='Новая'))
GO
ALTER TABLE [dbo].[Заявки] CHECK CONSTRAINT [chk_статус_заявки]
GO
ALTER TABLE [dbo].[Партнеры]  WITH CHECK ADD  CONSTRAINT [chk_рейтинг_партнера] CHECK  (([рейтинг]='Премьер' OR [рейтинг]='Высокий' OR [рейтинг]='Стандартный' OR [рейтинг]='Низкий'))
GO
ALTER TABLE [dbo].[Партнеры] CHECK CONSTRAINT [chk_рейтинг_партнера]
GO
ALTER TABLE [dbo].[Состав_заявки]  WITH CHECK ADD  CONSTRAINT [chk_количество_положительное] CHECK  (([количество]>(0)))
GO
ALTER TABLE [dbo].[Состав_заявки] CHECK CONSTRAINT [chk_количество_положительное]
GO
