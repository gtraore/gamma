USE [Gamma]
GO
INSERT [dbo].[User] ([Id], [Name], [FirstName], [Email], [Phone], [PasswordHash], [PasswordSalt], [Type], [Status], [CreationTime]) VALUES (N'b065c1da-bfb5-4f82-5a23-08d949f6ff30', N'BXq4zocH7yZ+9JJCzwkTUMmhR+eYzDCAhv2+rABR5oA=', N'z66vcxyLDobMoVyoZ1nSzNbDH14UPJoQq9o3T5wZKMM=', N'tgaoussou1@gmail.com', NULL, N'Q1y00NV2M+PTxP0o9wmxs5aksMVwmJuInlRJ9BPdS02UI9ml0tbK2nZLY0wKSVA0j+Z7TrT8kku7w49U9fQzBinkzguwx1cz9lVFQZT7Y/D5KmF9FWYD2F+mzFVKaAPAElgnQA//KOlc4izCiZcXYDiCCsnHy7/0xAmQ0nugdmqpczZFG7l0ocTKZKIIo7O3DLNm7YsgkUVOX++FuwAAW1RrK0D1Ryze18eg8qxOf0gg/GiDU1NLG4Tow9C3INeu4nZL0pG+TnBcPkOh0XW4coCALwnW4Ihr/YcVVYmnJ2oA9LDT+oC2rc8dF/QvljjQzC8yEwfw/KpquU8FjSkIuA==', N'kz8JeWxICaFBhmKNQGtMir6EC+iJ899VOdgCvzZtmaom+MvQctM0GpXZGNjxXlOxl0qwS4iPwFfpDI1+', 3, 1, CAST(N'2021-07-18T14:19:04.103' AS DateTime))
GO
INSERT [dbo].[Provider] ([Id], [UserId], [Name], [Coordinate], [Address], [PhotoPath], [PositiveCount], [NegativeCount], [CreationTime]) VALUES (N'f727e668-db25-47f5-a805-08d949f6ff26', N'b065c1da-bfb5-4f82-5a23-08d949f6ff30', N'Ceasar Pizza', NULL, N'ACI 2000', N'http://localhost:50900/app-images/Provider/202107181419141910.jpg', 0, 0, CAST(N'2021-07-18T14:19:04.103' AS DateTime))
GO
INSERT [dbo].[Menu] ([Id], [UserId], [ProviderId], [Name], [Description], [Status], [CreationTime]) VALUES (N'a673d3db-2883-4be4-7777-08d949f6ff47', N'b065c1da-bfb5-4f82-5a23-08d949f6ff30', N'f727e668-db25-47f5-a805-08d949f6ff26', N'Défaut', N'', 1, CAST(N'2021-07-18T14:19:04.323' AS DateTime))
GO
INSERT [dbo].[DishCategory] ([Id], [Name], [Status], [CreationTime]) VALUES (N'ee9763ea-6d4e-46e2-be50-08d949f71797', N'Pizza', 1, CAST(N'2021-07-18T14:19:45.117' AS DateTime))
GO
INSERT [dbo].[DishCategory] ([Id], [Name], [Status], [CreationTime]) VALUES (N'61d9d417-ea3d-4f43-be51-08d949f71797', N'Grillade', 1, CAST(N'2021-07-18T14:19:59.787' AS DateTime))
GO
INSERT [dbo].[Dish] ([Id], [MenuId], [DishCategoryId], [UserId], [ProviderId], [Name], [Description], [PhotoPath], [Price], [Currency], [ProcessOption], [PositiveCount], [NegativeCount], [Customizable], [Status], [CreationTime]) VALUES (N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'a673d3db-2883-4be4-7777-08d949f6ff47', N'ee9763ea-6d4e-46e2-be50-08d949f71797', N'b065c1da-bfb5-4f82-5a23-08d949f6ff30', N'f727e668-db25-47f5-a805-08d949f6ff26', N'Pizza personnalisée', NULL, N'http://localhost:50900/app-images/Dish/202107181430353016.jpg', CAST(4500.00 AS Decimal(20, 2)), N'CFA', 3, 0, 0, 1, 1, CAST(N'2021-07-18T14:30:26.000' AS DateTime))
GO
INSERT [dbo].[Promotion] ([Id], [Type], [Description], [StartTime], [EndTime], [DishId], [ProductId], [ToolId], [DiscoutAmount], [DiscoutRate], [OrderQuantity], [OfferQuantity], [Status], [CreationTime], [PhotoPath], [UserId], [ProviderId]) VALUES (N'd36a2cbe-43df-43db-bac3-08d94f92de3c', 3, N'3 pour 2', CAST(N'2021-07-18T00:00:00.000' AS DateTime), CAST(N'2021-07-31T00:00:00.000' AS DateTime), N'3cdd6dbc-b495-4921-85f4-08d949f7899b', NULL, NULL, NULL, NULL, 3, 1, 1, CAST(N'2021-07-25T17:37:26.000' AS DateTime), N'/assets/img/default.png', N'b065c1da-bfb5-4f82-5a23-08d949f6ff30', N'f727e668-db25-47f5-a805-08d949f6ff26')
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'3c3402ec-dfbc-46ff-63a8-08d949f20d8c', N'Beouf haché', 1, N'http://localhost:50900/app-images/Ingredient/202107181344100041.jpg', 1, CAST(N'2021-07-18T13:43:40.747' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'4a6b3ee3-1871-465f-63a9-08d949f20d8c', N'Merguez', 1, N'http://localhost:50900/app-images/Ingredient/202107181346065615.jpg', 1, CAST(N'2021-07-18T13:45:54.603' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'e06f456d-6b60-4a89-63aa-08d949f20d8c', N'Jambon de boeuf', 1, N'http://localhost:50900/app-images/Ingredient/202107181347076356.jpg', 1, CAST(N'2021-07-18T13:46:33.437' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'cfee3cfa-629d-42ce-63ab-08d949f20d8c', N'Jambon de dinde', 1, N'http://localhost:50900/app-images/Ingredient/202107181347274854.png', 1, CAST(N'2021-07-18T13:46:54.620' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'53a786cc-8e3c-4f19-63ac-08d949f20d8c', N'Émincé de poulet', 1, N'http://localhost:50900/app-images/Ingredient/202107181352336459.jpg', 1, CAST(N'2021-07-18T13:49:51.007' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'4be583ab-e910-4011-63ad-08d949f20d8c', N'Poulet teriyaki', 1, N'http://localhost:50900/app-images/Ingredient/202107181352223972.jpg', 1, CAST(N'2021-07-18T13:50:41.187' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'f99edf40-4fe6-47b2-63ae-08d949f20d8c', N'Poulet au curry', 1, N'http://localhost:50900/app-images/Ingredient/202107181352077307.png', 1, CAST(N'2021-07-18T13:51:50.143' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'9bd2f507-a8ff-470f-63af-08d949f20d8c', N'Thon', 1, N'http://localhost:50900/app-images/Ingredient/202107181353443873.jpg', 1, CAST(N'2021-07-18T13:53:06.737' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'5cc91b46-8f30-4a66-63b0-08d949f20d8c', N'Saumon', 1, N'http://localhost:50900/app-images/Ingredient/202107181353324126.jpg', 1, CAST(N'2021-07-18T13:53:15.317' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'9dac1c6c-8170-4e39-63b1-08d949f20d8c', N'Ananas', 2, N'http://localhost:50900/app-images/Ingredient/202107181359542572.jpg', 1, CAST(N'2021-07-18T13:59:44.687' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'e7385728-de9b-4530-63b2-08d949f20d8c', N'Fromage Boursin', 4, N'http://localhost:50900/app-images/Ingredient/202107181408122510.jpg', 1, CAST(N'2021-07-18T14:02:32.730' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'd228ffb0-cad4-4d0b-63b3-08d949f20d8c', N'Champignon', 3, N'http://localhost:50900/app-images/Ingredient/202107181407478455.jpg', 1, CAST(N'2021-07-18T14:02:49.690' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'97501e5a-1cff-493a-63b4-08d949f20d8c', N'Cheddar', 4, N'http://localhost:50900/app-images/Ingredient/202107181407557785.jpg', 1, CAST(N'2021-07-18T14:03:00.903' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'70859ad1-efd7-4a14-63b5-08d949f20d8c', N'Cheesy crust', 4, N'http://localhost:50900/app-images/Ingredient/202107181408050205.jpg', 1, CAST(N'2021-07-18T14:03:18.513' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'ed74f55a-15ce-4915-63b6-08d949f20d8c', N'Fromage de chèvre', 4, N'http://localhost:50900/app-images/Ingredient/202107181408228310.jpg', 1, CAST(N'2021-07-18T14:04:01.077' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'1f4bbd6b-59de-430c-63b7-08d949f20d8c', N'Parmesan', 4, N'http://localhost:50900/app-images/Ingredient/202107181408414007.jpg', 1, CAST(N'2021-07-18T14:04:17.013' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'0a8a5506-5eac-4029-63b8-08d949f20d8c', N'Mozzarella', 4, N'http://localhost:50900/app-images/Ingredient/202107181408326695.jpg', 1, CAST(N'2021-07-18T14:04:35.617' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'ac363b26-1e2a-49b5-63b9-08d949f20d8c', N'Oeuf', 1, N'http://localhost:50900/app-images/Ingredient/202107181409050798.jpg', 1, CAST(N'2021-07-18T14:04:49.830' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'5cc42e0e-31e9-4865-63ba-08d949f20d8c', N'Oignon jaune', 3, N'http://localhost:50900/app-images/Ingredient/202107181409130893.jpg', 1, CAST(N'2021-07-18T14:05:10.673' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'02120e3d-44d1-4740-63bb-08d949f20d8c', N'Oignon rouge', 3, N'http://localhost:50900/app-images/Ingredient/202107181409198444.jpg', 1, CAST(N'2021-07-18T14:05:23.807' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'97b37c84-0b2e-4b05-63bc-08d949f20d8c', N'Olive noire', 2, N'http://localhost:50900/app-images/Ingredient/202107181409282191.jpg', 1, CAST(N'2021-07-18T14:06:10.077' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'7de8588f-5e27-4cdb-63bd-08d949f20d8c', N'Poivron', 3, N'http://localhost:50900/app-images/Ingredient/202107181409382970.jpg', 1, CAST(N'2021-07-18T14:06:33.220' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'3e4b3f20-1790-4920-63be-08d949f20d8c', N'Pomme de terre', 3, N'http://localhost:50900/app-images/Ingredient/202107181409456656.jpg', 1, CAST(N'2021-07-18T14:06:46.317' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'6357301d-56a7-494f-63bf-08d949f20d8c', N'Tomate', 2, N'http://localhost:50900/app-images/Ingredient/202107181409567914.jpg', 1, CAST(N'2021-07-18T14:07:34.687' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'09c17319-4d13-4f9d-7eb1-08d94a05df57', N'Tomate', 7, N'http://localhost:50900/app-images/Ingredient/202107181606505751.jpg', 1, CAST(N'2021-07-18T16:05:33.127' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'ca88f760-4761-4f1a-7eb2-08d94a05df57', N'Barbecue', 7, N'http://localhost:50900/app-images/Ingredient/202107181606197794.jpg', 1, CAST(N'2021-07-18T16:05:50.147' AS DateTime))
GO
INSERT [dbo].[Ingredient] ([Id], [Name], [Type], [PhotoPath], [Status], [CreationTime]) VALUES (N'68f8363b-c253-445e-7eb3-08d94a05df57', N'Crème fraiche', 7, N'http://localhost:50900/app-images/Ingredient/202107181606329942.png', 1, CAST(N'2021-07-18T16:06:10.050' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'940b8fda-a9d9-48f0-d59a-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'3c3402ec-dfbc-46ff-63a8-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:31.963' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'9a743341-c346-4c34-d59b-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'4a6b3ee3-1871-465f-63a9-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.067' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'04fcbbaf-24ed-4d68-d59c-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'e06f456d-6b60-4a89-63aa-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.080' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'35542905-6550-428a-d59d-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'cfee3cfa-629d-42ce-63ab-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.087' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'edc60b6d-f0d9-40a1-d59e-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'53a786cc-8e3c-4f19-63ac-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.093' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'64160031-6577-458f-d59f-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'4be583ab-e910-4011-63ad-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.100' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'4008afc5-8c86-4084-d5a0-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'f99edf40-4fe6-47b2-63ae-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.103' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'39d052ae-3232-444f-d5a1-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'9bd2f507-a8ff-470f-63af-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.117' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'ea9055a1-94b0-4b39-d5a2-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'5cc91b46-8f30-4a66-63b0-08d949f20d8c', 2, CAST(1000.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.123' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'c09469a5-971b-456f-d5a3-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'9dac1c6c-8170-4e39-63b1-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.130' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'b47b5950-fccb-41c9-d5a4-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'e7385728-de9b-4530-63b2-08d949f20d8c', 2, CAST(1500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.143' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'611bce01-6e51-4eee-d5a5-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'd228ffb0-cad4-4d0b-63b3-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.150' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'3b610dc9-217d-4714-d5a6-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'97501e5a-1cff-493a-63b4-08d949f20d8c', 2, CAST(1500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.167' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'24ad9f7b-48ed-4bdf-d5a7-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'70859ad1-efd7-4a14-63b5-08d949f20d8c', 2, CAST(1500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.190' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'4c08d7a6-bc42-4050-d5a8-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'ed74f55a-15ce-4915-63b6-08d949f20d8c', 2, CAST(1500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.197' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'810efca7-f768-45b0-d5a9-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'1f4bbd6b-59de-430c-63b7-08d949f20d8c', 2, CAST(1500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.207' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'4368edee-c67a-484f-d5aa-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'0a8a5506-5eac-4029-63b8-08d949f20d8c', 2, CAST(1500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.217' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'273ac4d8-5b9e-4a2c-d5ab-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'ac363b26-1e2a-49b5-63b9-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.227' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'4f2222bd-4e1f-4d06-d5ac-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'5cc42e0e-31e9-4865-63ba-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.277' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'a0761e0b-568c-43cd-d5ad-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'02120e3d-44d1-4740-63bb-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.283' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'0b110211-3c2c-4844-d5ae-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'97b37c84-0b2e-4b05-63bc-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.297' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'd397e37a-6f3a-4f30-d5af-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'7de8588f-5e27-4cdb-63bd-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.303' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'd28fed80-9bc9-42fc-d5b0-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'3e4b3f20-1790-4920-63be-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.330' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'24d7e87d-f45f-4774-d5b1-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'6357301d-56a7-494f-63bf-08d949f20d8c', 2, CAST(500.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.347' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'2e809a33-6342-4c66-d5b2-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'09c17319-4d13-4f9d-7eb1-08d94a05df57', 1, CAST(0.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.353' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'ba7d12f2-af1f-435f-d5b3-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'ca88f760-4761-4f1a-7eb2-08d94a05df57', 1, CAST(0.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.363' AS DateTime))
GO
INSERT [dbo].[DishIngredient] ([Id], [DishId], [IngredientId], [IncludeOption], [IncludePricing], [CreationTime]) VALUES (N'40f00988-78f3-4496-d5b4-08d94a06916b', N'3cdd6dbc-b495-4921-85f4-08d949f7899b', N'68f8363b-c253-445e-7eb3-08d94a05df57', 1, CAST(0.00 AS Decimal(20, 2)), CAST(N'2021-07-18T16:10:32.373' AS DateTime))
GO
