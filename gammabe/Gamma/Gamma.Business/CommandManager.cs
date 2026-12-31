using Gamma.Business.Contracts;
using Gamma.Business.Helpers;
using Gamma.Data.Contracts;
using Gamma.Data.Entities;
using Gamma.Data.Entities.Enums;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Gamma.Business.Models.DTO;
using System.Linq;
using Gamma.Business.Extensions;

namespace Gamma.Business
{
    /// <summary>
    /// Représente les services d'un espace de travail.
    /// </summary>
    public class CommandManager : ICommandManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(CommandManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CommandManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public CommandManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<CommandDetail> CreateAsync(CommandDetail entity)
        {
            var command = entity.ToNewEntity<CommandDetail, Command>();
            command = await _uow.CommandStore.CreateAsync(command);
            var commandDetail = command.ToDetail<Command, CommandDetail>();

            return commandDetail;
        }

        /// <inheritdoc/>
        public async Task<CommandDetail> UpdateAsync(CommandDetail entity)
        {
            var command = await _uow.CommandStore.FindAsync(x => x.Id == entity.Id);

            command.DeliveryTimeOption = entity.DeliveryTimeOption;
            command.DeliveryTimeValue = entity.DeliveryTimeValue;
            command.DestinationCoordinate = entity.DestinationCoordinate;
            command.Instruction = entity.Instruction;
            command.ProcessOption = entity.ProcessOption;
            command.SourceCoordinate = entity.SourceCoordinate;
            command.Status = entity.Status;

            await _uow.CommandStore.UpdateAsync(command);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<Command> DeleteAsync(Guid id)
        {
            var command = await _uow.CommandStore.FindAsync(x => x.Id == id);
            command.Status = CommandStatus.Deleted;
            command = await _uow.CommandStore.UpdateAsync(command);
            return command;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Command, bool>> whereExpression)
        {
            return await _uow.CommandStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<CommandDetail> FindAsync(Guid id)
        {
            var command = await _uow.CommandStore.FindAsync(id);
            var commandDetail = command.ToNewEntity<Command, CommandDetail>();

            var dishSelection = _uow.DishSelectionStore.FindAllAsync(x => x.CommandId == commandDetail.Id).Result;

            foreach (var selection in dishSelection)
            {
                var dish = _uow.DishStore.FindAsync(x => x.Id == selection.DishId).Result;
                var dishItem = dish.ToNewEntity<Dish, DishItem>();
                dishItem.Quantity = selection.Quantity;

                var ingredientSelection = _uow.DishIngredientSelectionStore.FindAllAsync(x => x.Id == selection.DishId).Result;

                var dishIngredientSelection = new Models.DTO.DishIngredientSelection();
                dishIngredientSelection.Dish = dishItem;

                foreach (var ingredient in ingredientSelection)
                {
                    dishIngredientSelection.SelectedIngredients.Add(new IngredientSelection
                    {
                        IngredientId = ingredient.IngredientId,
                        Ingredient = ingredient.Ingredient,
                        IncludeOption = ingredient.IncludeOption,
                        IncludePricing = ingredient.IncludePricing,
                        Quantity = ingredient.Quantity
                    });
                }

                if (commandDetail.SelectedDishes.Exists(x => x.Category.Id == dish.DishCategoryId))
                {
                    commandDetail.SelectedDishes.Find(x => x.Category.Id == dish.DishCategoryId).SelectedDishes.Add(dishIngredientSelection);
                }
                else
                {
                    var newSelection = new Models.DTO.DishSelection();
                    newSelection.Category = _uow.DishCategoryStore.FindAsync(x => x.Id == dish.DishCategoryId).Result;
                    newSelection.SelectedDishes.Add(dishIngredientSelection);
                    commandDetail.SelectedDishes.Add(newSelection);
                }
            }

            var productSelection = _uow.ProductSelectionStore.FindAllAsync(x => x.CommandId == commandDetail.Id).Result;

            foreach (var selection in productSelection)
            {
                var product = _uow.ProductStore.FindAsync(x => x.Id == selection.ProductId).Result;
                var productItem = product.ToNewEntity<Product, ProductItem>();
                productItem.Quantity = selection.Quantity;

                if (commandDetail.SelectedProducts.Exists(x => x.Category.Id == product.ProductCategoryId))
                {
                    commandDetail.SelectedProducts.Find(x => x.Category.Id == product.ProductCategoryId).SelectedProducts.Add(productItem);
                }
                else
                {
                    var newSelection = new Models.DTO.ProductSelection();
                    newSelection.Category = _uow.ProductCategoryStore.FindAsync(x => x.Id == product.ProductCategoryId).Result;
                    newSelection.SelectedProducts.Add(productItem);
                    commandDetail.SelectedProducts.Add(newSelection);
                }
            }

            var toolSelection = _uow.ToolSelectionStore.FindAllAsync(x => x.CommandId == commandDetail.Id).Result;

            foreach (var selection in toolSelection)
            {
                var tool = _uow.ToolStore.FindAsync(x => x.Id == selection.ToolId).Result;
                var toolItem = tool.ToNewEntity<Tool, ToolItem>();
                toolItem.Quantity = selection.Quantity;

                if (commandDetail.SelectedTools.Exists(x => x.Category.Id == tool.ToolCategoryId))
                {
                    commandDetail.SelectedTools.Find(x => x.Category.Id == tool.ToolCategoryId).SelectedTools.Add(toolItem);
                }
                else
                {
                    var newSelection = new Models.DTO.ToolSelection();
                    newSelection.Category = _uow.ToolCategoryStore.FindAsync(x => x.Id == tool.ToolCategoryId).Result;
                    newSelection.SelectedTools.Add(toolItem);
                    commandDetail.SelectedTools.Add(newSelection);
                }
            }

            return commandDetail;
        }

        /// <inheritdoc/>
        public async Task<CommandDetail> FindAsync(Expression<Func<Command, bool>> whereExpression)
        {
            var command = await _uow.CommandStore.FindAsync(whereExpression);

            if (command != null)
            {
                return await FindAsync(command.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<CommandItem> GetCommandListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredCommandQuery(filters);
            var filteredCommands = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<CommandItem>();
            foreach (Command command in filteredCommands)
            {
                rows.Add(new CommandItem
                {
                    Id = command.Id,
                    DelivrerId = command.DelivrerId,
                    DelivrerUserId = command.DelivrerUserId,
                    PersonId = command.PersonId,
                    PersonUserId = command.PersonUserId,
                    ProviderId = command.ProviderId,
                    ProviderUserId = command.ProviderUserId,
                    DeliveryTimeOption = command.DeliveryTimeOption,
                    DeliveryTimeValue = command.DeliveryTimeValue,
                    Number = command.Number,
                    ProcessOption = command.ProcessOption,
                    Status = command.Status
                });
            }

            return new DefaultSearchResults<CommandItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Command> GetFilteredCommandQuery(Dictionary<string, string> filters)
        {
            IQueryable<Command> commandQuery = _uow.CommandStore.GetQuery("Provider,Person,Delivrer");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "providerId":
                        commandQuery = _uow.CommandStore.FilterQuery(commandQuery, x => x.ProviderId == new Guid(filters[key]));
                        break;

                    case "personId":
                        commandQuery = _uow.CommandStore.FilterQuery(commandQuery, x => x.PersonId == new Guid(filters[key]));
                        break;

                    case "delivrerId":
                        commandQuery = _uow.CommandStore.FilterQuery(commandQuery, x => x.DelivrerId == new Guid(filters[key]));
                        break;

                    case "processOption":
                        commandQuery = _uow.CommandStore.FilterQuery(commandQuery, x => x.ProcessOption == (CommandProcessOption)int.Parse(filters[key]));
                        break;

                    case "deliveryTimeOption":
                        commandQuery = _uow.CommandStore.FilterQuery(commandQuery, x => x.DeliveryTimeOption == (DeliveryTimeOption)int.Parse(filters[key]));
                        break;

                    case "status":
                        commandQuery = _uow.CommandStore.FilterQuery(commandQuery, x => x.Status == (CommandStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return commandQuery;
        }
    }
}
