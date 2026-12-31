using log4net;
using Microsoft.EntityFrameworkCore;
using Gamma.Data.Entities;
using SoftFluent.EntityFrameworkCore.DataEncryption;
using SoftFluent.EntityFrameworkCore.DataEncryption.Providers;

namespace Gamma.Data.Contexts
{
    public class GammaContext : DbContext
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(GammaContext));
        private readonly byte[] _encryptionKey = { 62, 45, 30, 48, 15, 94, 27, 89, 34, 87, 79, 97, 23, 217, 47, 49, 79, 43, 49, 45, 32, 74, 39, 92, 49, 42, 48, 94, 34, 84, 82, 32 };
        private readonly byte[] _encryptionIV = { 56, 80, 43, 3, 71, 84, 43, 74, 8, 45, 76, 34, 67, 44, 63, 32, 251, 35, 65, 89, 43, 66, 53, 35, 54, 89, 67, 78, 12, 54, 56, 78 };
        private readonly IEncryptionProvider _provider;

        public GammaContext(DbContextOptions<GammaContext> options) : base(options)
        {
#pragma warning disable CS0618 // Le type ou le membre est obsolète
            _provider = new AesProvider(_encryptionKey, _encryptionIV);
#pragma warning restore CS0618 // Le type ou le membre est obsolète
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyUtcDateTimeConverter();
            builder.UseEncryption(_provider);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Logger.InfoFormat("Configuring DbContext");
        }
        public DbSet<User> User { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Delivrer> Delivrer { get; set; }
        public DbSet<Provider> Provider { get; set; }
        public DbSet<Person> Person { get; set; }
        public DbSet<Circle> Circle { get; set; }
        public DbSet<Template> Template { get; set; }
        public DbSet<Communication> Communication { get; set; }
        public DbSet<MenuType> MenuType { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<DishCategory> DishCategory { get; set; }
        public DbSet<Dish> Dish { get; set; }
        public DbSet<Ingredient> Ingredient { get; set; }
        public DbSet<ProductCategory> ProductCategory { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ToolCategory> ToolCategory { get; set; }
        public DbSet<Tool> Tool { get; set; }
        public DbSet<Promotion> Promotion { get; set; }
        public DbSet<Basket> Basket { get; set; }
        public DbSet<Command> Command { get; set; }
        public DbSet<DishIngredient> DishIngredient { get; set; }
        public DbSet<DishSelection> DishSelection { get; set; }
        public DbSet<DishIngredientSelection> DishIngredientSelection { get; set; }
        public DbSet<ProductSelection> ProductSelection { get; set; }
        public DbSet<ToolSelection> ToolSelection { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<Group> Group { get; set; }
        public DbSet<Membership> Membership { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Citizen> Citizen { get; set; }
        public DbSet<Citizenship> Citizenship { get; set; }
        public DbSet<ContractLevel> ContractLevel { get; set; }
        public DbSet<NeedLevel> NeedLevel { get; set; }
        public DbSet<NeedProcess> NeedProcess { get; set; }
        public DbSet<Contract> Contract { get; set; }
        public DbSet<Revision> Revision { get; set; }
        public DbSet<Vote> Vote { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<Participation> Participation { get; set; }
        public DbSet<Community> Community { get; set; }
        public DbSet<CommunityVisibility> CommunityVisibility { get; set; }
        public DbSet<CommunityAdministration> CommunityAdministration { get; set; }
        public DbSet<Jonction> Jonction { get; set; }
        public DbSet<UserPublication> UserPublication { get; set; }
        public DbSet<UserPublicationVisibility> UserPublicationVisibility { get; set; }
        public DbSet<CommunityPublication> CommunityPublication { get; set; }
        public DbSet<Photo> Photo { get; set; }
        public DbSet<Video> Video { get; set; }
        public DbSet<PersonConversation> PersonConversation { get; set; }
        public DbSet<UserMessage> UserMessage { get; set; }
        public DbSet<GroupConversation> GroupConversation { get; set; }
        public DbSet<GroupMessage> GroupMessage { get; set; }
        public DbSet<CommunityConversation> CommunityConversation { get; set; }
        public DbSet<CommunityMessage> CommunityMessage { get; set; }
        public DbSet<ContractComment> ContractComment { get; set; }
        public DbSet<RevisionComment> RevisionComment { get; set; }
        public DbSet<EventComment> EventComment { get; set; }
        public DbSet<MenuComment> MenuComment { get; set; }
        public DbSet<DishComment> DishComment { get; set; }
        public DbSet<ProductComment> ProductComment { get; set; }
        public DbSet<ToolComment> ToolComment { get; set; }
        public DbSet<PromotionComment> PromotionComment { get; set; }
        public DbSet<UserPublicationComment> UserPublicationComment { get; set; }
        public DbSet<CommunityPublicationComment> CommunityPublicationComment { get; set; }
        public DbSet<PhotoComment> PhotoComment { get; set; }
        public DbSet<VideoComment> VideoComment { get; set; }
        public DbSet<ContractResponse> ContractResponse { get; set; }
        public DbSet<RevisionResponse> RevisionResponse { get; set; }
        public DbSet<EventResponse> EventResponse { get; set; }
        public DbSet<MenuResponse> MenuResponse { get; set; }
        public DbSet<DishResponse> DishResponse { get; set; }
        public DbSet<ProductResponse> ProductResponse { get; set; }
        public DbSet<ToolResponse> ToolResponse { get; set; }
        public DbSet<PromotionResponse> PromotionResponse { get; set; }
        public DbSet<UserPublicationResponse> UserPublicationResponse { get; set; }
        public DbSet<CommunityPublicationResponse> CommunityPublicationResponse { get; set; }
        public DbSet<PhotoResponse> PhotoResponse { get; set; }
        public DbSet<VideoResponse> VideoResponse { get; set; }
        public DbSet<ContractReaction> ContractReaction { get; set; }
        public DbSet<RevisionReaction> RevisionReaction { get; set; }
        public DbSet<EventReaction> EventReaction { get; set; }
        public DbSet<MenuReaction> MenuReaction { get; set; }
        public DbSet<DishReaction> DishReaction { get; set; }
        public DbSet<ProductReaction> ProductReaction { get; set; }
        public DbSet<ToolReaction> ToolReaction { get; set; }
        public DbSet<PromotionReaction> PromotionReaction { get; set; }
        public DbSet<UserPublicationReaction> UserPublicationReaction { get; set; }
        public DbSet<CommunityPublicationReaction> CommunityPublicationReaction { get; set; }
        public DbSet<PhotoReaction> PhotoReaction { get; set; }
        public DbSet<VideoReaction> VideoReaction { get; set; }
        public DbSet<ContractShare> ContractShare { get; set; }
        public DbSet<RevisionShare> RevisionShare { get; set; }
        public DbSet<EventShare> EventShare { get; set; }
        public DbSet<MenuShare> MenuShare { get; set; }
        public DbSet<DishShare> DishShare { get; set; }
        public DbSet<ProductShare> ProductShare { get; set; }
        public DbSet<ToolShare> ToolShare { get; set; }
        public DbSet<PromotionShare> PromotionShare { get; set; }
        public DbSet<UserPublicationShare> UserPublicationShare { get; set; }
        public DbSet<CommunityPublicationShare> CommunityPublicationShare { get; set; }
        public DbSet<PhotoShare> PhotoShare { get; set; }
        public DbSet<VideoShare> VideoShare { get; set; }
        public DbSet<MessageReaction> MessageReaction { get; set; }
        public DbSet<CommentReaction> CommentReaction { get; set; }
        public DbSet<ResponseReaction> ResponseReaction { get; set; }
    }
}
