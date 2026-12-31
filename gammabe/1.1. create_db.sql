Use [Gamma];

IF OBJECT_ID('dbo.[ResponseReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[ResponseReaction];

IF OBJECT_ID('dbo.[CommentReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[CommentReaction];

IF OBJECT_ID('dbo.[MessageReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[MessageReaction];

IF OBJECT_ID('dbo.[VideoShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[VideoShare];

IF OBJECT_ID('dbo.[VideoReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[VideoReaction];

IF OBJECT_ID('dbo.[VideoResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[VideoResponse];

IF OBJECT_ID('dbo.[VideoComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[VideoComment];

IF OBJECT_ID('dbo.[PhotoShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[PhotoShare];

IF OBJECT_ID('dbo.[PhotoReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[PhotoReaction];

IF OBJECT_ID('dbo.[PhotoResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[PhotoResponse];

IF OBJECT_ID('dbo.[PhotoComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[PhotoComment];

IF OBJECT_ID('dbo.[CommunityPublicationShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[CommunityPublicationShare];

IF OBJECT_ID('dbo.[CommunityPublicationReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[CommunityPublicationReaction];

IF OBJECT_ID('dbo.[CommunityPublicationResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[CommunityPublicationResponse];

IF OBJECT_ID('dbo.[CommunityPublicationComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[CommunityPublicationComment];

IF OBJECT_ID('dbo.[UserPublicationShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[UserPublicationShare];

IF OBJECT_ID('dbo.[UserPublicationReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[UserPublicationReaction];

IF OBJECT_ID('dbo.[UserPublicationResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[UserPublicationResponse];

IF OBJECT_ID('dbo.[UserPublicationComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[UserPublicationComment];

IF OBJECT_ID('dbo.[PromotionShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[PromotionShare];

IF OBJECT_ID('dbo.[PromotionReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[PromotionReaction];

IF OBJECT_ID('dbo.[PromotionResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[PromotionResponse];

IF OBJECT_ID('dbo.[PromotionComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[PromotionComment];

IF OBJECT_ID('dbo.[ToolShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[ToolShare];

IF OBJECT_ID('dbo.[ToolReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[ToolReaction];

IF OBJECT_ID('dbo.[ToolResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[ToolResponse];

IF OBJECT_ID('dbo.[ToolComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[ToolComment];

IF OBJECT_ID('dbo.[ProductShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[ProductShare];

IF OBJECT_ID('dbo.[ProductReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[ProductReaction];

IF OBJECT_ID('dbo.[ProductResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[ProductResponse];

IF OBJECT_ID('dbo.[ProductComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[ProductComment];

IF OBJECT_ID('dbo.[DishShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[DishShare];

IF OBJECT_ID('dbo.[DishReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[DishReaction];

IF OBJECT_ID('dbo.[DishResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[DishResponse];

IF OBJECT_ID('dbo.[DishComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[DishComment];

IF OBJECT_ID('dbo.[MenuShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[MenuShare];

IF OBJECT_ID('dbo.[MenuReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[MenuReaction];

IF OBJECT_ID('dbo.[MenuResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[MenuResponse];

IF OBJECT_ID('dbo.[MenuComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[MenuComment];

IF OBJECT_ID('dbo.[EventShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[EventShare];

IF OBJECT_ID('dbo.[EventReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[EventReaction];

IF OBJECT_ID('dbo.[EventResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[EventResponse];

IF OBJECT_ID('dbo.[EventComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[EventComment];

IF OBJECT_ID('dbo.[RevisionShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[RevisionShare];

IF OBJECT_ID('dbo.[RevisionReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[RevisionReaction];

IF OBJECT_ID('dbo.[RevisionResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[RevisionResponse];

IF OBJECT_ID('dbo.[RevisionComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[RevisionComment];

IF OBJECT_ID('dbo.[ContractShare]', 'U') IS NOT NULL
  DROP TABLE dbo.[ContractShare];

IF OBJECT_ID('dbo.[ContractReaction]', 'U') IS NOT NULL
  DROP TABLE dbo.[ContractReaction];

IF OBJECT_ID('dbo.[ContractResponse]', 'U') IS NOT NULL
  DROP TABLE dbo.[ContractResponse];

IF OBJECT_ID('dbo.[ContractComment]', 'U') IS NOT NULL
  DROP TABLE dbo.[ContractComment];

IF OBJECT_ID('dbo.[Transaction]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Transaction];

IF OBJECT_ID('dbo.[ToolSelection]', 'U') IS NOT NULL 
  DROP TABLE dbo.[ToolSelection];

IF OBJECT_ID('dbo.[ProductSelection]', 'U') IS NOT NULL 
  DROP TABLE dbo.[ProductSelection];

IF OBJECT_ID('dbo.[DishIngredientSelection]', 'U') IS NOT NULL 
  DROP TABLE dbo.[DishIngredientSelection];
  
IF OBJECT_ID('dbo.[DishSelection]', 'U') IS NOT NULL 
  DROP TABLE dbo.[DishSelection];

IF OBJECT_ID('dbo.[Command]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Command];

IF OBJECT_ID('dbo.[Basket]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Basket];

IF OBJECT_ID('dbo.[Promotion]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Promotion];

IF OBJECT_ID('dbo.[Tool]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Tool];

IF OBJECT_ID('dbo.[ToolCategory]', 'U') IS NOT NULL 
  DROP TABLE dbo.[ToolCategory];

IF OBJECT_ID('dbo.[Product]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Product];

IF OBJECT_ID('dbo.[ProductCategory]', 'U') IS NOT NULL 
  DROP TABLE dbo.[ProductCategory];

IF OBJECT_ID('dbo.[DishIngredient]', 'U') IS NOT NULL 
  DROP TABLE dbo.[DishIngredient];

IF OBJECT_ID('dbo.[Ingredient]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Ingredient];

IF OBJECT_ID('dbo.[Dish]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Dish];

IF OBJECT_ID('dbo.[DishCategory]', 'U') IS NOT NULL 
  DROP TABLE dbo.[DishCategory];

IF OBJECT_ID('dbo.[Menu]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Menu];

IF OBJECT_ID('dbo.[MenuType]', 'U') IS NOT NULL 
  DROP TABLE dbo.[MenuType];

IF OBJECT_ID('dbo.[CommunityMessage]', 'U') IS NOT NULL 
  DROP TABLE dbo.[CommunityMessage];

IF OBJECT_ID('dbo.[CommunityConversation]', 'U') IS NOT NULL 
  DROP TABLE dbo.[CommunityConversation];

IF OBJECT_ID('dbo.[GroupMessage]', 'U') IS NOT NULL 
  DROP TABLE dbo.[GroupMessage];

IF OBJECT_ID('dbo.[GroupConversation]', 'U') IS NOT NULL 
  DROP TABLE dbo.[GroupConversation];

IF OBJECT_ID('dbo.[UserMessage]', 'U') IS NOT NULL 
  DROP TABLE dbo.[UserMessage];

IF OBJECT_ID('dbo.[PersonConversation]', 'U') IS NOT NULL 
  DROP TABLE dbo.[PersonConversation];

IF OBJECT_ID('dbo.[Video]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Video];

IF OBJECT_ID('dbo.[Photo]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Photo];

IF OBJECT_ID('dbo.[CommunityPublication]', 'U') IS NOT NULL 
  DROP TABLE dbo.[CommunityPublication];

IF OBJECT_ID('dbo.[UserPublicationVisibility]', 'U') IS NOT NULL 
  DROP TABLE dbo.[UserPublicationVisibility];

IF OBJECT_ID('dbo.[UserPublication]', 'U') IS NOT NULL 
  DROP TABLE dbo.[UserPublication];

IF OBJECT_ID('dbo.[Jonction]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Jonction];

IF OBJECT_ID('dbo.[CommunityAdministration]', 'U') IS NOT NULL 
  DROP TABLE dbo.[CommunityAdministration];

IF OBJECT_ID('dbo.[CommunityVisibility]', 'U') IS NOT NULL 
  DROP TABLE dbo.[CommunityVisibility];

IF OBJECT_ID('dbo.[Community]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Community];

IF OBJECT_ID('dbo.[Participation]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Participation];

IF OBJECT_ID('dbo.[Event]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Event];

IF OBJECT_ID('dbo.[Vote]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Vote];

IF OBJECT_ID('dbo.[Revision]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Revision];

IF OBJECT_ID('dbo.[Contract]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Contract];

IF OBJECT_ID('dbo.[NeedProcess]', 'U') IS NOT NULL 
  DROP TABLE dbo.[NeedProcess];

IF OBJECT_ID('dbo.[NeedLevel]', 'U') IS NOT NULL 
  DROP TABLE dbo.[NeedLevel];

IF OBJECT_ID('dbo.[ContractLevel]', 'U') IS NOT NULL 
  DROP TABLE dbo.[ContractLevel];
  
IF OBJECT_ID('dbo.[Citizenship]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Citizenship];

IF OBJECT_ID('dbo.[Citizen]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Citizen];

IF OBJECT_ID('dbo.[Country]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Country];
  
IF OBJECT_ID('dbo.[Communication]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Communication];
  
IF OBJECT_ID('dbo.[Template]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Template];
  
IF OBJECT_ID('dbo.[Circle]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Circle];
  
IF OBJECT_ID('dbo.[Person]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Person];

IF OBJECT_ID('dbo.[Provider]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Provider];

IF OBJECT_ID('dbo.[Delivrer]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Delivrer];

IF OBJECT_ID('dbo.[Employee]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Employee];

IF OBJECT_ID('dbo.[Membership]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Membership];

IF OBJECT_ID('dbo.[Group]', 'U') IS NOT NULL 
  DROP TABLE dbo.[Group];

IF OBJECT_ID('dbo.[User]', 'U') IS NOT NULL 
  DROP TABLE dbo.[User];

CREATE TABLE [User] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    FirstName varchar(256) NOT NULL,
    Email varchar(256),
    Phone varchar(256),
    PasswordHash varchar(512) NOT NULL,
    PasswordSalt varchar(128) NOT NULL,
    Type int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Group] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    InitiatingUserId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Description varchar(1024),
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (InitiatingUserId) REFERENCES [User](Id)
);

CREATE TABLE [Membership] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    GroupId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (GroupId) REFERENCES [Group](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Employee] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    Access int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Delivrer] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    Civility varchar(60) NOT NULL,
    BirthDate datetime NOT NULL,
    Type int NOT NULL,
	RateOption int NOT NULL,
	RateValue decimal(20, 2) NOT NULL,
	RateCurrency varchar(256) NOT NULL,
	PositiveCount int NOT NULL,
	NegativeCount int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Provider] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Coordinate varchar(256),
    Address varchar(1024),
    PhotoPath varchar(1024),
	PositiveCount int NOT NULL,
	NegativeCount int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Person] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    Civility varchar(60) NOT NULL,
    BirthDate datetime NOT NULL,
    Coordinate varchar(256),
    Address varchar(1024),
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Circle] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    LinkedUserId uniqueidentifier NOT NULL,
    LinkedPersonId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (PersonId) REFERENCES [Person](Id),
    FOREIGN KEY (LinkedUserId) REFERENCES [User](Id),
    FOREIGN KEY (LinkedPersonId) REFERENCES [Person](Id)
);

CREATE TABLE [Template] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Type int NOT NULL,
    Code varchar(256) NOT NULL,
    Subject varchar(256) NOT NULL,
    Message varchar(1024) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Communication] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    TemplateId uniqueidentifier NOT NULL,
    SenderUserId uniqueidentifier NOT NULL,
    ReceiverUserId uniqueidentifier NOT NULL,
    TemplateCode varchar(256) NOT NULL,
    DiffusionDate datetime NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (TemplateId) REFERENCES [Template](Id),
    FOREIGN KEY (SenderUserId) REFERENCES [User](Id),
    FOREIGN KEY (ReceiverUserId) REFERENCES [User](Id)
);

CREATE TABLE [Country] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Guidline varchar(1024) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Citizen] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id)
);

CREATE TABLE [Citizenship] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    CountryId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (CountryId) REFERENCES [Country](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id)
);

CREATE TABLE [ContractLevel] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Position int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [NeedLevel] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Position int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [NeedProcess] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    NeedLevelId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (NeedLevelId) REFERENCES [NeedLevel](Id)
);

CREATE TABLE [Contract] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    ContractLevelId uniqueidentifier NOT NULL,
    NeedLevelId uniqueidentifier NOT NULL,
    NeedProcessId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    LastUpdate datetime NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (ContractLevelId) REFERENCES [ContractLevel](Id),
	FOREIGN KEY (NeedLevelId) REFERENCES [NeedLevel](Id),
	FOREIGN KEY (NeedProcessId) REFERENCES [NeedProcess](Id)
);

CREATE TABLE [Revision] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    ContractId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    ContractLevelId uniqueidentifier NOT NULL,
    NeedLevelId uniqueidentifier NOT NULL,
    NeedProcessId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    LastUpdate datetime NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (ContractId) REFERENCES [Contract](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (ContractLevelId) REFERENCES [ContractLevel](Id),
	FOREIGN KEY (NeedLevelId) REFERENCES [NeedLevel](Id),
	FOREIGN KEY (NeedProcessId) REFERENCES [NeedProcess](Id)
);

CREATE TABLE [Vote] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    ContractId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    Expression int NOT NULL,
    LastUpdate datetime NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (ContractId) REFERENCES [Contract](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id)
);

CREATE TABLE [Event] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    StartTime datetime NOT NULL,
    EndTime datetime NOT NULL,
    Description varchar(1024),
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id)
);

CREATE TABLE [Participation] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    EventId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (EventId) REFERENCES [Event](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id)
);

CREATE TABLE [Community] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    InitiatingUserId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Description varchar(1024),
    Visibility int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (InitiatingUserId) REFERENCES [User](Id)
);

CREATE TABLE [CommunityVisibility] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    CommunityId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (CommunityId) REFERENCES [Community](Id)
);

CREATE TABLE [CommunityAdministration] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    CommunityId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (CommunityId) REFERENCES [Community](Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Jonction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    CommunityId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (CommunityId) REFERENCES [Community](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [UserPublication] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    Content varchar(max),
    SharedPublicationId uniqueidentifier,
    Visibility int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id)
);

CREATE TABLE [UserPublicationVisibility] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserPublicationId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (UserPublicationId) REFERENCES [UserPublication](Id)
);

CREATE TABLE [CommunityPublication] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    CommunityId uniqueidentifier NOT NULL,
    Content varchar(max),
    SharedPublicationId uniqueidentifier,
    Visibility int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (CommunityId) REFERENCES [Community](Id)
);

CREATE TABLE [Photo] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ReferenceId uniqueidentifier NOT NULL,
    ReferenceType int NOT NULL,
    Title varchar(1024) NOT NULL,
    FilePath varchar(1024) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Video] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ReferenceId uniqueidentifier NOT NULL,
    ReferenceType int NOT NULL,
    Title varchar(1024) NOT NULL,
    FilePath varchar(1024) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [PersonConversation] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    SenderUserId uniqueidentifier NOT NULL,
    SenderPersonId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (SenderUserId) REFERENCES [User](Id),
	FOREIGN KEY (SenderPersonId) REFERENCES [Person](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id)
);

CREATE TABLE [UserMessage] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    PersonConversationId uniqueidentifier NOT NULL,
    SenderUserId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (PersonConversationId) REFERENCES [PersonConversation](Id),
	FOREIGN KEY (SenderUserId) REFERENCES [User](Id)
);

CREATE TABLE [GroupConversation] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    GroupId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (GroupId) REFERENCES [Group](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [GroupMessage] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    GroupConversationId uniqueidentifier NOT NULL,
    SenderUserId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (GroupConversationId) REFERENCES [GroupConversation](Id),
	FOREIGN KEY (SenderUserId) REFERENCES [User](Id)
);

CREATE TABLE [CommunityConversation] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    CommunityId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (CommunityId) REFERENCES [Community](Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [CommunityMessage] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    CommunityConversationId uniqueidentifier NOT NULL,
    SenderUserId uniqueidentifier,
    SenderCommunityId uniqueidentifier,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (CommunityConversationId) REFERENCES [CommunityConversation](Id),
	FOREIGN KEY (SenderUserId) REFERENCES [User](Id),
	FOREIGN KEY (SenderCommunityId) REFERENCES [Community](Id)
);

CREATE TABLE [MenuType] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Menu] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ProviderId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Description varchar(1024),
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (ProviderId) REFERENCES [Provider](Id)
);

CREATE TABLE [DishCategory] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Dish] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    MenuId uniqueidentifier NOT NULL,
	DishCategoryId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
	ProviderId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Description varchar(1024),
    PhotoPath varchar(1024),
	Price decimal(20, 2) NOT NULL,
	Currency varchar(256) NOT NULL,
	ProcessOption int NOT NULL,
	PositiveCount int NOT NULL,
	NegativeCount int NOT NULL,
	Customizable bit NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (MenuId) REFERENCES [Menu](Id),
    FOREIGN KEY (DishCategoryId) REFERENCES [DishCategory](Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (ProviderId) REFERENCES [Provider](Id)
);

CREATE TABLE [Ingredient] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
	Type int NOT NULL,
    PhotoPath varchar(1024),
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [DishIngredient] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    DishId uniqueidentifier NOT NULL,
    IngredientId uniqueidentifier NOT NULL,
    IncludeOption int NOT NULL,
    IncludePricing decimal(20, 2) NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (DishId) REFERENCES [Dish](Id),
    FOREIGN KEY (IngredientId) REFERENCES [Ingredient](Id)
);

CREATE TABLE [ProductCategory] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Product] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    ProductCategoryId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
	ProviderId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Description varchar(1024),
    PhotoPath varchar(1024),
	Weight varchar(256) NOT NULL,
	Dimension varchar(256) NOT NULL,
	Price decimal(20, 2) NOT NULL,
	Currency varchar(256) NOT NULL,
	ProcessOption int NOT NULL,
	MeasureUnit int NOT NULL,
	MeasureValue varchar(256),
	PositiveCount int NOT NULL,
	NegativeCount int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (ProductCategoryId) REFERENCES [ProductCategory](Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (ProviderId) REFERENCES [Provider](Id)
);

CREATE TABLE [ToolCategory] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    Name varchar(256) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id)
);

CREATE TABLE [Tool] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    ToolCategoryId uniqueidentifier NOT NULL,
    UserId uniqueidentifier NOT NULL,
	ProviderId uniqueidentifier NOT NULL,
    Name varchar(256) NOT NULL,
    Description varchar(1024),
    PhotoPath varchar(1024),
	Weight varchar(256) NOT NULL,
	Dimension varchar(256) NOT NULL,
	Price decimal(20, 2) NOT NULL,
	Currency varchar(256) NOT NULL,
	ProcessOption int NOT NULL,
	MeasureUnit int NOT NULL,
	MeasureValue varchar(256),
	PositiveCount int NOT NULL,
	NegativeCount int NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (ToolCategoryId) REFERENCES [ToolCategory](Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (ProviderId) REFERENCES [Provider](Id)
);

CREATE TABLE [Promotion] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
	ProviderId uniqueidentifier NOT NULL,
    PhotoPath varchar(1024),
	Type int NOT NULL,
    Description varchar(1024),
    StartTime datetime NOT NULL,
    EndTime datetime NOT NULL,
    DishId uniqueidentifier,
    ProductId uniqueidentifier,
    ToolId uniqueidentifier,
	DiscoutAmount decimal(20, 2),
	DiscoutRate int,
	OrderQuantity int,
	OfferQuantity int,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (ProviderId) REFERENCES [Provider](Id),
    FOREIGN KEY (DishId) REFERENCES [Dish](Id),
    FOREIGN KEY (ProductId) REFERENCES [Product](Id),
    FOREIGN KEY (ToolId) REFERENCES [Tool](Id)
);

CREATE TABLE [Basket] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [Command] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    PersonUserId uniqueidentifier NOT NULL,
    ProviderUserId uniqueidentifier NOT NULL,
    DelivrerUserId uniqueidentifier,
    PersonId uniqueidentifier NOT NULL,
    ProviderId uniqueidentifier NOT NULL,
    DelivrerId uniqueidentifier,
    Number varchar(256) NOT NULL,
    SourceCoordinate varchar(256),
    DestinationCoordinate varchar(256),
    Instruction varchar(256),
	ProcessOption int NOT NULL,
	DeliveryTimeOption int NOT NULL,
	DeliveryTimeValue datetime,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (PersonUserId) REFERENCES [User](Id),
    FOREIGN KEY (ProviderUserId) REFERENCES [User](Id),
    FOREIGN KEY (DelivrerUserId) REFERENCES [User](Id),
    FOREIGN KEY (PersonId) REFERENCES [Person](Id),
    FOREIGN KEY (ProviderId) REFERENCES [Provider](Id),
    FOREIGN KEY (DelivrerId) REFERENCES [Delivrer](Id)
);

CREATE TABLE [DishSelection] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    DishId uniqueidentifier NOT NULL,
    BasketId uniqueidentifier,
    CommandId uniqueidentifier,
    Quantity int NOT NULL,
    Instruction varchar(256),
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (DishId) REFERENCES [Dish](Id),
    FOREIGN KEY (BasketId) REFERENCES [Basket](Id),
    FOREIGN KEY (CommandId) REFERENCES [Command](Id)
);

CREATE TABLE [DishIngredientSelection] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    DishSelectionId uniqueidentifier NOT NULL,
    IngredientId uniqueidentifier NOT NULL,
    Quantity int NOT NULL,
    IncludeOption int NOT NULL,
    IncludePricing decimal(20, 2) NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (DishSelectionId) REFERENCES [DishSelection](Id),
    FOREIGN KEY (IngredientId) REFERENCES [Ingredient](Id)
);

CREATE TABLE [ProductSelection] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    ProductId uniqueidentifier NOT NULL,
    BasketId uniqueidentifier,
    CommandId uniqueidentifier,
    Quantity int NOT NULL,
    Instruction varchar(256),
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (ProductId) REFERENCES [Product](Id),
    FOREIGN KEY (BasketId) REFERENCES [Basket](Id),
    FOREIGN KEY (CommandId) REFERENCES [Command](Id)
);

CREATE TABLE [ToolSelection] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    ToolId uniqueidentifier NOT NULL,
    BasketId uniqueidentifier,
    CommandId uniqueidentifier,
    Quantity int NOT NULL,
    Instruction varchar(256),
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (ToolId) REFERENCES [Tool](Id),
    FOREIGN KEY (BasketId) REFERENCES [Basket](Id),
    FOREIGN KEY (CommandId) REFERENCES [Command](Id)
);

CREATE TABLE [Transaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    CommandId uniqueidentifier,
    Type int NOT NULL,
    Mode int NOT NULL,
    Amount decimal(20, 2) NOT NULL,
    Currency varchar(256) NOT NULL,
    NotificationToken varchar(256),
    OrderId varchar(256),
    TransactionId varchar(256),
    Status int NOT NULL,
    TransactionTime datetime,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
    FOREIGN KEY (UserId) REFERENCES [User](Id),
    FOREIGN KEY (CommandId) REFERENCES [Command](Id)
);

CREATE TABLE [ContractComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    ContractId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (ContractId) REFERENCES [Contract](Id)
);

CREATE TABLE [ContractResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    ContractCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (ContractCommentId) REFERENCES [ContractComment](Id)
);

CREATE TABLE [ContractReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    ContractId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (ContractId) REFERENCES [Contract](Id)
);

CREATE TABLE [ContractShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    ContractId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (ContractId) REFERENCES [Contract](Id)
);

CREATE TABLE [RevisionComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    RevisionId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (RevisionId) REFERENCES [Revision](Id)
);

CREATE TABLE [RevisionResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    RevisionCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (RevisionCommentId) REFERENCES [RevisionComment](Id)
);

CREATE TABLE [RevisionReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    RevisionId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (RevisionId) REFERENCES [Revision](Id)
);

CREATE TABLE [RevisionShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    RevisionId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (RevisionId) REFERENCES [Revision](Id)
);

CREATE TABLE [EventComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    EventId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (EventId) REFERENCES [Event](Id)
);

CREATE TABLE [EventResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    EventCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (EventCommentId) REFERENCES [EventComment](Id)
);

CREATE TABLE [EventReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    EventId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (EventId) REFERENCES [Event](Id)
);

CREATE TABLE [EventShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PersonId uniqueidentifier NOT NULL,
    CitizenId uniqueidentifier NOT NULL,
    EventId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PersonId) REFERENCES [Person](Id),
	FOREIGN KEY (CitizenId) REFERENCES [Citizen](Id),
	FOREIGN KEY (EventId) REFERENCES [Event](Id)
);

CREATE TABLE [MenuComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    MenuId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (MenuId) REFERENCES [Menu](Id)
);

CREATE TABLE [MenuResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    MenuCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (MenuCommentId) REFERENCES [MenuComment](Id)
);

CREATE TABLE [MenuReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    MenuId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (MenuId) REFERENCES [Menu](Id)
);

CREATE TABLE [MenuShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    MenuId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (MenuId) REFERENCES [Menu](Id)
);

CREATE TABLE [DishComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    DishId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (DishId) REFERENCES [Dish](Id)
);

CREATE TABLE [DishResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    DishCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (DishCommentId) REFERENCES [DishComment](Id)
);

CREATE TABLE [DishReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    DishId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (DishId) REFERENCES [Dish](Id)
);

CREATE TABLE [DishShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    DishId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (DishId) REFERENCES [Dish](Id)
);

CREATE TABLE [ProductComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ProductId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ProductId) REFERENCES [Product](Id)
);

CREATE TABLE [ProductResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ProductCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ProductCommentId) REFERENCES [ProductComment](Id)
);

CREATE TABLE [ProductReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ProductId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ProductId) REFERENCES [Product](Id)
);

CREATE TABLE [ProductShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ProductId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ProductId) REFERENCES [Product](Id)
);

CREATE TABLE [ToolComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ToolId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ToolId) REFERENCES [Tool](Id)
);

CREATE TABLE [ToolResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ToolCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ToolCommentId) REFERENCES [ToolComment](Id)
);

CREATE TABLE [ToolReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ToolId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ToolId) REFERENCES [Tool](Id)
);

CREATE TABLE [ToolShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ToolId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (ToolId) REFERENCES [Tool](Id)
);

CREATE TABLE [PromotionComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PromotionId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PromotionId) REFERENCES [Promotion](Id)
);

CREATE TABLE [PromotionResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PromotionCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PromotionCommentId) REFERENCES [PromotionComment](Id)
);

CREATE TABLE [PromotionReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PromotionId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PromotionId) REFERENCES [Promotion](Id)
);

CREATE TABLE [PromotionShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PromotionId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PromotionId) REFERENCES [Promotion](Id)
);

CREATE TABLE [UserPublicationComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    UserPublicationId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (UserPublicationId) REFERENCES [UserPublication](Id)
);

CREATE TABLE [UserPublicationResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    UserPublicationCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (UserPublicationCommentId) REFERENCES [UserPublicationComment](Id)
);

CREATE TABLE [UserPublicationReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    UserPublicationId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (UserPublicationId) REFERENCES [UserPublication](Id)
);

CREATE TABLE [UserPublicationShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    UserPublicationId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (UserPublicationId) REFERENCES [UserPublication](Id)
);

CREATE TABLE [CommunityPublicationComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    CommunityPublicationId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (CommunityPublicationId) REFERENCES [CommunityPublication](Id)
);

CREATE TABLE [CommunityPublicationResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    CommunityPublicationCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (CommunityPublicationCommentId) REFERENCES [CommunityPublicationComment](Id)
);

CREATE TABLE [CommunityPublicationReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    CommunityPublicationId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (CommunityPublicationId) REFERENCES [CommunityPublication](Id)
);

CREATE TABLE [CommunityPublicationShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    CommunityPublicationId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (CommunityPublicationId) REFERENCES [CommunityPublication](Id)
);

CREATE TABLE [PhotoComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PhotoId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PhotoId) REFERENCES [Photo](Id)
);

CREATE TABLE [PhotoResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PhotoCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PhotoCommentId) REFERENCES [PhotoComment](Id)
);

CREATE TABLE [PhotoReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PhotoId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PhotoId) REFERENCES [Photo](Id)
);

CREATE TABLE [PhotoShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    PhotoId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (PhotoId) REFERENCES [Photo](Id)
);

CREATE TABLE [VideoComment] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    VideoId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (VideoId) REFERENCES [Video](Id)
);

CREATE TABLE [VideoResponse] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    VideoCommentId uniqueidentifier NOT NULL,
    Content varchar(max) NOT NULL,
    Status int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (VideoCommentId) REFERENCES [VideoComment](Id)
);

CREATE TABLE [VideoReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    VideoId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (VideoId) REFERENCES [Video](Id)
);

CREATE TABLE [VideoShare] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    VideoId uniqueidentifier NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id),
	FOREIGN KEY (VideoId) REFERENCES [Video](Id)
);

CREATE TABLE [MessageReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ReferenceId uniqueidentifier NOT NULL,
    ReactionReferenceType int NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [CommentReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ReferenceId uniqueidentifier NOT NULL,
    ReactionReferenceType int NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE TABLE [ResponseReaction] (
    Id uniqueidentifier NOT NULL DEFAULT NEWID(),
    UserId uniqueidentifier NOT NULL,
    ReferenceId uniqueidentifier NOT NULL,
    ReactionReferenceType int NOT NULL,
    Type int NOT NULL,
    CreationTime datetime NOT NULL,
    PRIMARY KEY (Id),
	FOREIGN KEY (UserId) REFERENCES [User](Id)
);

CREATE NONCLUSTERED INDEX [index_notification_token] ON [Transaction]
(
    [NotificationToken] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];

UPDATE STATISTICS [Transaction];
