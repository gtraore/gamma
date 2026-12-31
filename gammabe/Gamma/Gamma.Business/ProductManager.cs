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
    public class ProductManager : IProductManager
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(ProductManager));

        private readonly IApplicationUnitOfWork _uow;

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ProductManager"/>.
        /// </summary>
        /// <param name="uow">Unité de travail de l'application.</param>
        public ProductManager(IApplicationUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <inheritdoc/>
        public async Task<ProductDetail> CreateAsync(ProductDetail entity)
        {
            var product = entity.ToNewEntity<ProductDetail, Product>();
            product = await _uow.ProductStore.CreateAsync(product);
            var productDetail = product.ToDetail<Product, ProductDetail>();

            return productDetail;
        }

        /// <inheritdoc/>
        public async Task<ProductDetail> UpdateAsync(ProductDetail entity)
        {
            var product = await _uow.ProductStore.FindAsync(x => x.Id == entity.Id);

            product.ProductCategoryId = entity.ProductCategoryId;
            product.Name = entity.Name;
            product.Description = entity.Description;
            product.PhotoPath = entity.PhotoPath;
            product.Weight = entity.Weight;
            product.Dimension = entity.Dimension;
            product.Price = entity.Price;
            product.Currency = entity.Currency;
            product.ProcessOption = entity.ProcessOption;
            product.MeasureUnit = entity.MeasureUnit;
            product.MeasureValue = entity.MeasureValue;
            product.Status = entity.Status;

            await _uow.ProductStore.UpdateAsync(product);

            return entity;
        }

        /// <inheritdoc/>
        public async Task<ProductDetail> UpdatePhotoAsync(Guid id, string fileLink)
        {
            var product = await _uow.ProductStore.FindAsync(id);

            product.PhotoPath = fileLink;
            await _uow.ProductStore.UpdateAsync(product);

            return await FindAsync(id);
        }

        /// <inheritdoc/>
        public async Task<Product> DeleteAsync(Guid id)
        {
            var product = await _uow.ProductStore.FindAsync(x => x.Id == id);
            product.Status = ProductStatus.Deleted;
            product = await _uow.ProductStore.UpdateAsync(product);
            return product;
        }

        /// <inheritdoc/>
        public async Task<bool> ExistsAsync(Expression<Func<Product, bool>> whereExpression)
        {
            return await _uow.ProductStore.ExistsAsync(whereExpression);
        }

        /// <inheritdoc/>
        public async Task<ProductDetail> FindAsync(Guid id)
        {
            var product = await _uow.ProductStore.FindAsync(id);
            var productDetail = product.ToNewEntity<Product, ProductDetail>();

            var photos = await _uow.PhotoStore.FindAllAsync(x => x.ReferenceId == product.Id && x.ReferenceType == PhotoReferenceType.Product);

            foreach (Photo p in photos)
            {
                var photoItem = p.ToNewEntity<Photo, PhotoItem>();
                productDetail.Photos.Add(photoItem);
            }

            var videos = await _uow.VideoStore.FindAllAsync(x => x.ReferenceId == product.Id && x.ReferenceType == VideoReferenceType.Product);

            foreach (Video v in videos)
            {
                var videoItem = v.ToNewEntity<Video, VideoItem>();
                productDetail.Videos.Add(videoItem);
            }

            var promotions = await _uow.PromotionStore.FindAllAsync(x => x.ProductId == product.Id);

            foreach (Promotion p in promotions)
            {
                var promotionItem = p.ToNewEntity<Promotion, PromotionItem>();
                productDetail.Promotions.Add(promotionItem);
            }

            var comments = await _uow.ProductCommentStore.FindAllAsync(x => x.ProductId == product.Id);

            foreach (ProductComment c in comments)
            {
                var commentItem = c.ToNewEntity<ProductComment, CommentItem>();
                productDetail.Comments.Add(commentItem);
            }

            var reactions = await _uow.ProductReactionStore.FindAllAsync(x => x.ProductId == product.Id);

            foreach (ProductReaction r in reactions)
            {
                var reactionItem = r.ToNewEntity<ProductReaction, ReactionItem>();
                productDetail.Reactions.Add(reactionItem);
            }

            var shares = await _uow.ProductShareStore.FindAllAsync(x => x.ProductId == product.Id);

            foreach (ProductShare s in shares)
            {
                var shareItem = s.ToNewEntity<ProductShare, ShareItem>();
                productDetail.Shares.Add(shareItem);
            }

            return productDetail;
        }

        /// <inheritdoc/>
        public async Task<ProductDetail> FindAsync(Expression<Func<Product, bool>> whereExpression)
        {
            var product = await _uow.ProductStore.FindAsync(whereExpression);

            if (product != null)
            {
                return await FindAsync(product.Id);
            }

            return null;
        }

        /// <inheritdoc/>
        public DefaultSearchResults<ProductItem> GetProductListAsync(int pageIndex, int pageSize, Dictionary<string, string> filters)
        {
            var filteredRequest = GetFilteredProductQuery(filters);
            var filteredProducts = (pageIndex == -1) ? filteredRequest.ToList() : filteredRequest.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            var rows = new List<ProductItem>();
            foreach (Product product in filteredProducts)
            {
                rows.Add(new ProductItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    PhotoPath = product.PhotoPath,
                    Weight = product.Weight,
                    Dimension = product.Dimension,
                    Price = product.Price,
                    Currency = product.Currency,
                    MeasureValue = product.MeasureValue,
                    PositiveCount = product.PositiveCount,
                    NegativeCount = product.NegativeCount,
                    ProductCategoryName = product.ProductCategory.Name,
                    ProviderName = product.Provider.Name,
                    ProcessOptionName = EnumUtils.GetNameOfProcessOption(product.ProcessOption),
                    MeasureUnitName = EnumUtils.GetNameOfMeasureUnit(product.MeasureUnit),
                    StatusName = EnumUtils.GetNameOfProductStatus(product.Status)
                });
            }

            return new DefaultSearchResults<ProductItem>
            {
                Page = pageIndex,
                CountPerPage = pageSize,
                TotalCount = filteredRequest.Count(),
                Results = rows
            };
        }

        private IQueryable<Product> GetFilteredProductQuery(Dictionary<string, string> filters)
        {
            IQueryable<Product> productQuery = _uow.ProductStore.GetQuery("ProductCategory,Provider");

            foreach (string key in filters.Keys)
            {
                if (string.IsNullOrEmpty(filters[key])) continue;

                switch (key)
                {
                    case "providerId":
                        productQuery = _uow.ProductStore.FilterQuery(productQuery, x => x.ProviderId == new Guid(filters[key]));
                        break;

                    case "productCategoryId":
                        productQuery = _uow.ProductStore.FilterQuery(productQuery, x => x.ProductCategoryId == new Guid(filters[key]));
                        break;

                    case "name":
                        productQuery = _uow.ProductStore.FilterQuery(productQuery, x => x.Name.StartsWith(filters[key]));
                        break;

                    case "status":
                        productQuery = _uow.ProductStore.FilterQuery(productQuery, x => x.Status == (ProductStatus)int.Parse(filters[key]));
                        break;
                }
            }

            return productQuery;
        }
    }
}
