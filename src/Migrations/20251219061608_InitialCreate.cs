using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgencyCardPro.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgencySettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AgencyName = table.Column<string>(type: "TEXT", nullable: false),
                    LogoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Address = table.Column<string>(type: "TEXT", nullable: true),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    Website = table.Column<string>(type: "TEXT", nullable: true),
                    PrimaryColor = table.Column<string>(type: "TEXT", nullable: false),
                    SecondaryColor = table.Column<string>(type: "TEXT", nullable: false),
                    PdfFooterText = table.Column<string>(type: "TEXT", nullable: true),
                    PdfHeaderHtml = table.Column<string>(type: "TEXT", nullable: true),
                    DefaultPdfTemplate = table.Column<string>(type: "TEXT", nullable: false),
                    PdfFontFamily = table.Column<string>(type: "TEXT", nullable: false),
                    PdfShowLogo = table.Column<bool>(type: "INTEGER", nullable: false),
                    PdfShowImages = table.Column<bool>(type: "INTEGER", nullable: false),
                    PdfShowMealPlan = table.Column<bool>(type: "INTEGER", nullable: false),
                    PdfShowFooter = table.Column<bool>(type: "INTEGER", nullable: false),
                    RateCardActivationMode = table.Column<int>(type: "INTEGER", nullable: false),
                    RateCardRequireValidityDates = table.Column<bool>(type: "INTEGER", nullable: false),
                    RateCardOverlapHandling = table.Column<int>(type: "INTEGER", nullable: false),
                    RateCardAutoArchiveExpired = table.Column<bool>(type: "INTEGER", nullable: false),
                    QuotePrefix = table.Column<string>(type: "TEXT", nullable: false),
                    QuoteNumberFormat = table.Column<string>(type: "TEXT", nullable: false),
                    NextQuoteSequence = table.Column<int>(type: "INTEGER", nullable: false),
                    QuoteResetSequenceYearly = table.Column<bool>(type: "INTEGER", nullable: false),
                    QuoteSequenceLastResetYear = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgencySettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsAdmin = table.Column<bool>(type: "INTEGER", nullable: false),
                    MustChangePassword = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Symbol = table.Column<string>(type: "TEXT", nullable: true),
                    ExchangeRate = table.Column<decimal>(type: "TEXT", precision: 18, scale: 6, nullable: false),
                    DefaultMarkup = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    RoundingRule = table.Column<int>(type: "INTEGER", nullable: false),
                    IsBaseCurrency = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastApiUpdate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastManualUpdate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Destinations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CountryCode = table.Column<string>(type: "TEXT", nullable: true),
                    CountryName = table.Column<string>(type: "TEXT", nullable: true),
                    Region = table.Column<string>(type: "TEXT", nullable: true),
                    CoverImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Destinations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MealPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RateCardTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    ForType = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    SeasonsJson = table.Column<string>(type: "TEXT", nullable: false),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateCardTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RateCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ForType = table.Column<int>(type: "INTEGER", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    ContactName = table.Column<string>(type: "TEXT", nullable: true),
                    ContactEmail = table.Column<string>(type: "TEXT", nullable: true),
                    ContactPhone = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Key = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Company = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    Address = table.Column<string>(type: "TEXT", nullable: true),
                    Country = table.Column<string>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedByUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clients_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Clients_AspNetUsers_ModifiedByUserId",
                        column: x => x.ModifiedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "InventoryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    BaseCost = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Address = table.Column<string>(type: "TEXT", nullable: true),
                    Rating = table.Column<int>(type: "INTEGER", nullable: true),
                    DestinationId = table.Column<int>(type: "INTEGER", nullable: true),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: true),
                    Supplier = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItems_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_InventoryItems_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReferenceNumber = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    ClientId = table.Column<int>(type: "INTEGER", nullable: true),
                    ClientName = table.Column<string>(type: "TEXT", nullable: false),
                    ClientEmail = table.Column<string>(type: "TEXT", nullable: true),
                    ClientPhone = table.Column<string>(type: "TEXT", nullable: true),
                    OutputCurrency = table.Column<string>(type: "TEXT", nullable: false),
                    MarkupPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    TemplateLayout = table.Column<string>(type: "TEXT", nullable: false),
                    GroupBy = table.Column<string>(type: "TEXT", nullable: false),
                    ShowImages = table.Column<bool>(type: "INTEGER", nullable: false),
                    ShowMealPlan = table.Column<bool>(type: "INTEGER", nullable: false),
                    ShowFooter = table.Column<bool>(type: "INTEGER", nullable: false),
                    ShowRoomDescriptions = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    InternalNotes = table.Column<string>(type: "TEXT", nullable: true),
                    ValidUntil = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    TravelStartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    TravelEndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    FilterByTravelDates = table.Column<bool>(type: "INTEGER", nullable: false),
                    ItemOverrides = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedById = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedById = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quotes_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quotes_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Quotes_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RateCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    InventoryItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    DefaultMealPlanId = table.Column<int>(type: "INTEGER", nullable: true),
                    ContractCurrency = table.Column<string>(type: "TEXT", nullable: false),
                    ValidFrom = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    ValidTo = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedById = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedById = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateCards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RateCards_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RateCards_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RateCards_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RateCards_MealPlans_DefaultMealPlanId",
                        column: x => x.DefaultMealPlanId,
                        principalTable: "MealPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteId = table.Column<int>(type: "INTEGER", nullable: true),
                    BookingRef = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    ClientId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClientReference = table.Column<string>(type: "TEXT", nullable: true),
                    TravelStartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    TravelEndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Pax = table.Column<int>(type: "INTEGER", nullable: false),
                    LeadGuestName = table.Column<string>(type: "TEXT", nullable: true),
                    LeadGuestNationality = table.Column<string>(type: "TEXT", nullable: true),
                    TotalCost = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalSelling = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalProfit = table.Column<decimal>(type: "TEXT", nullable: false),
                    CostCurrencyCode = table.Column<string>(type: "TEXT", nullable: false),
                    SellingCurrencyCode = table.Column<string>(type: "TEXT", nullable: false),
                    InternalNotes = table.Column<string>(type: "TEXT", nullable: true),
                    SpecialRequests = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ConfirmedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedByUserId = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedById = table.Column<string>(type: "TEXT", nullable: true),
                    ModifiedById = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookings_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bookings_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuoteEmailLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    ToEmail = table.Column<string>(type: "TEXT", nullable: false),
                    Subject = table.Column<string>(type: "TEXT", nullable: false),
                    CustomMessage = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    ErrorMessage = table.Column<string>(type: "TEXT", nullable: true),
                    SentAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SentByUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuoteEmailLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuoteEmailLogs_AspNetUsers_SentByUserId",
                        column: x => x.SentByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_QuoteEmailLogs_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuoteLineItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    InventoryItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    UnitCost = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuoteLineItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuoteLineItems_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalTable: "InventoryItems",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuoteLineItems_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuoteVersions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    VersionNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    VersionNotes = table.Column<string>(type: "TEXT", nullable: true),
                    ConfigSnapshot = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuoteVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuoteVersions_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_QuoteVersions_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuoteRateCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    QuoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    RateCardId = table.Column<int>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuoteRateCards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuoteRateCards_Quotes_QuoteId",
                        column: x => x.QuoteId,
                        principalTable: "Quotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuoteRateCards_RateCards_RateCardId",
                        column: x => x.RateCardId,
                        principalTable: "RateCards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RateSeasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RateCardId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsBlackout = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateSeasons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RateSeasons_RateCards_RateCardId",
                        column: x => x.RateCardId,
                        principalTable: "RateCards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookingId = table.Column<int>(type: "INTEGER", nullable: false),
                    RateCardId = table.Column<int>(type: "INTEGER", nullable: true),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: true),
                    ServiceName = table.Column<string>(type: "TEXT", nullable: false),
                    ServiceType = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    ServiceDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Nights = table.Column<int>(type: "INTEGER", nullable: true),
                    CostPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    CostCurrencyCode = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    Pax = table.Column<int>(type: "INTEGER", nullable: false),
                    SupplierStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ConfirmedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SupplierReference = table.Column<string>(type: "TEXT", nullable: true),
                    SupplierNotes = table.Column<string>(type: "TEXT", nullable: true),
                    VoucherSent = table.Column<bool>(type: "INTEGER", nullable: false),
                    VoucherSentAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PaidToSupplier = table.Column<bool>(type: "INTEGER", nullable: false),
                    PaidToSupplierAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingItems_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingItems_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RoomRates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RateSeasonId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    RateCategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    MealPlanId = table.Column<int>(type: "INTEGER", nullable: true),
                    WeekdayRate = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    WeekendRate = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    IsIncluded = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomRates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomRates_MealPlans_MealPlanId",
                        column: x => x.MealPlanId,
                        principalTable: "MealPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_RoomRates_RateCategories_RateCategoryId",
                        column: x => x.RateCategoryId,
                        principalTable: "RateCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoomRates_RateSeasons_RateSeasonId",
                        column: x => x.RateSeasonId,
                        principalTable: "RateSeasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomRates_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AgencySettings",
                columns: new[] { "Id", "Address", "AgencyName", "CreatedAt", "DefaultPdfTemplate", "Email", "LogoUrl", "NextQuoteSequence", "PdfFontFamily", "PdfFooterText", "PdfHeaderHtml", "PdfShowFooter", "PdfShowImages", "PdfShowLogo", "PdfShowMealPlan", "Phone", "PrimaryColor", "QuoteNumberFormat", "QuotePrefix", "QuoteResetSequenceYearly", "QuoteSequenceLastResetYear", "RateCardActivationMode", "RateCardAutoArchiveExpired", "RateCardOverlapHandling", "RateCardRequireValidityDates", "SecondaryColor", "UpdatedAt", "Website" },
                values: new object[] { 1, null, "Travel Agency", new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), "grid", null, null, 1, "default", "Terms & Conditions Apply. Rates are subject to availability.", null, true, true, true, true, null, "#10B981", "{PREFIX}-{YEAR}-{SEQ:4}", "QT", true, null, 0, false, 0, false, "#064E3B", new DateTime(2025, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), null });

            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "Code", "DefaultMarkup", "ExchangeRate", "IsActive", "IsBaseCurrency", "LastApiUpdate", "LastManualUpdate", "Name", "RoundingRule", "Symbol" },
                values: new object[,]
                {
                    { 1, "ZAR", 0m, 1m, true, true, null, null, "South African Rand", 0, "R" },
                    { 2, "USD", 0m, 0.055m, true, false, null, null, "US Dollar", 0, "$" },
                    { 3, "EUR", 0m, 0.051m, true, false, null, null, "Euro", 0, "€" },
                    { 4, "GBP", 0m, 0.044m, true, false, null, null, "British Pound", 0, "£" },
                    { 5, "SAR", 0m, 0.21m, true, false, null, null, "Saudi Riyal", 0, "﷼" },
                    { 6, "AED", 0m, 0.20m, true, false, null, null, "UAE Dirham", 0, "د.إ" },
                    { 7, "INR", 0m, 4.6m, true, false, null, null, "Indian Rupee", 0, "₹" },
                    { 8, "PKR", 0m, 15.3m, true, false, null, null, "Pakistani Rupee", 0, "₨" },
                    { 9, "EGP", 0m, 1.7m, true, false, null, null, "Egyptian Pound", 0, "E£" }
                });

            migrationBuilder.InsertData(
                table: "MealPlans",
                columns: new[] { "Id", "Code", "Description", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "RO", "No meals included", true, "Room Only", 1 },
                    { 2, "BB", "Breakfast included", true, "Bed & Breakfast", 2 },
                    { 3, "HB", "Breakfast and dinner included", true, "Half Board", 3 },
                    { 4, "FB", "All meals included", true, "Full Board", 4 },
                    { 5, "AI", "All meals, snacks, and beverages included", true, "All Inclusive", 5 }
                });

            migrationBuilder.InsertData(
                table: "RateCardTemplates",
                columns: new[] { "Id", "CreatedAt", "Description", "ForType", "IsSystem", "Name", "SeasonsJson" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Peak, High, Shoulder, and Low seasons - typical for most hotels", 0, true, "4-Season Standard", "[\r\n    {\"name\":\"Peak Season\",\"monthStart\":12,\"dayStart\":15,\"monthEnd\":1,\"dayEnd\":10,\"sortOrder\":1,\"notes\":\"Christmas/New Year period\"},\r\n    {\"name\":\"High Season\",\"monthStart\":6,\"dayStart\":15,\"monthEnd\":8,\"dayEnd\":31,\"sortOrder\":2,\"notes\":\"Winter peak (Southern Hemisphere)\"},\r\n    {\"name\":\"Shoulder Season\",\"monthStart\":9,\"dayStart\":1,\"monthEnd\":11,\"dayEnd\":30,\"sortOrder\":3,\"notes\":\"Moderate demand period\"},\r\n    {\"name\":\"Low Season\",\"monthStart\":2,\"dayStart\":1,\"monthEnd\":5,\"dayEnd\":31,\"sortOrder\":4,\"notes\":\"Off-peak rates\"}\r\n]" },
                    { 2, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Peak and Regular seasons - for resorts with simple pricing", 0, true, "2-Season Simple", "[\r\n    {\"name\":\"Peak Season\",\"monthStart\":12,\"dayStart\":1,\"monthEnd\":2,\"dayEnd\":28,\"sortOrder\":1,\"notes\":\"High demand period\"},\r\n    {\"name\":\"Regular Season\",\"monthStart\":3,\"dayStart\":1,\"monthEnd\":11,\"dayEnd\":30,\"sortOrder\":2,\"notes\":\"Standard rates\"}\r\n]" },
                    { 3, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Single rate all year - for properties with static pricing", 0, true, "Year-Round Fixed", "[\r\n    {\"name\":\"Standard Rate\",\"monthStart\":1,\"dayStart\":1,\"monthEnd\":12,\"dayEnd\":31,\"sortOrder\":1,\"notes\":\"Fixed rate throughout the year\"}\r\n]" },
                    { 4, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Green, Shoulder, High, Peak, and Festive - typical for African lodges", 0, true, "Safari Lodge (5-Season)", "[\r\n    {\"name\":\"Festive Season\",\"monthStart\":12,\"dayStart\":20,\"monthEnd\":1,\"dayEnd\":5,\"sortOrder\":1,\"notes\":\"Christmas & New Year premium\"},\r\n    {\"name\":\"Peak Season\",\"monthStart\":7,\"dayStart\":1,\"monthEnd\":10,\"dayEnd\":31,\"sortOrder\":2,\"notes\":\"Dry season - best wildlife viewing\"},\r\n    {\"name\":\"High Season\",\"monthStart\":6,\"dayStart\":1,\"monthEnd\":6,\"dayEnd\":30,\"sortOrder\":3,\"notes\":\"Early dry season\"},\r\n    {\"name\":\"Shoulder Season\",\"monthStart\":11,\"dayStart\":1,\"monthEnd\":12,\"dayEnd\":19,\"sortOrder\":4,\"notes\":\"Transition period\"},\r\n    {\"name\":\"Green Season\",\"monthStart\":1,\"dayStart\":6,\"monthEnd\":5,\"dayEnd\":31,\"sortOrder\":5,\"notes\":\"Rainy season - lower rates\"}\r\n]" },
                    { 5, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Economy, Business, and First Class tiers", 1, true, "3-Class Airline", "[\r\n    {\"name\":\"Economy Class\",\"sortOrder\":1},\r\n    {\"name\":\"Business Class\",\"sortOrder\":2},\r\n    {\"name\":\"First Class\",\"sortOrder\":3}\r\n]" },
                    { 6, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Economy only with fare types", 1, true, "Budget Airline", "[\r\n    {\"name\":\"Basic Economy\",\"sortOrder\":1,\"notes\":\"No baggage, no changes\"},\r\n    {\"name\":\"Standard Economy\",\"sortOrder\":2,\"notes\":\"Includes baggage\"},\r\n    {\"name\":\"Flex Economy\",\"sortOrder\":3,\"notes\":\"Changeable/refundable\"}\r\n]" },
                    { 7, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Standard adult and child rates", 2, true, "Adult/Child Pricing", "[\r\n    {\"name\":\"Adult\",\"sortOrder\":1,\"notes\":\"12+ years\"},\r\n    {\"name\":\"Child\",\"sortOrder\":2,\"notes\":\"2-11 years\"},\r\n    {\"name\":\"Infant\",\"sortOrder\":3,\"notes\":\"0-2 years (usually free)\"}\r\n]" },
                    { 8, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Shared group vs private tour options", 2, true, "Group Tour Pricing", "[\r\n    {\"name\":\"Shared Group - Adult\",\"sortOrder\":1},\r\n    {\"name\":\"Shared Group - Child\",\"sortOrder\":2},\r\n    {\"name\":\"Private Tour (per person)\",\"sortOrder\":3},\r\n    {\"name\":\"Private Tour (per vehicle)\",\"sortOrder\":4}\r\n]" },
                    { 9, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Standard vehicle types from sedan to coach", 3, true, "Vehicle Fleet", "[\r\n    {\"name\":\"Sedan (1-3 pax)\",\"sortOrder\":1},\r\n    {\"name\":\"SUV (1-5 pax)\",\"sortOrder\":2},\r\n    {\"name\":\"Van (1-7 pax)\",\"sortOrder\":3},\r\n    {\"name\":\"Minibus (8-14 pax)\",\"sortOrder\":4},\r\n    {\"name\":\"Coach (15-45 pax)\",\"sortOrder\":5}\r\n]" },
                    { 10, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Premium and luxury vehicle options", 3, true, "Luxury Transfers", "[\r\n    {\"name\":\"Executive Sedan\",\"sortOrder\":1,\"notes\":\"Mercedes E-Class or similar\"},\r\n    {\"name\":\"Luxury SUV\",\"sortOrder\":2,\"notes\":\"Range Rover or similar\"},\r\n    {\"name\":\"VIP Van\",\"sortOrder\":3,\"notes\":\"Mercedes V-Class or similar\"},\r\n    {\"name\":\"Limousine\",\"sortOrder\":4,\"notes\":\"Stretch limo\"}\r\n]" },
                    { 11, new DateTime(2025, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Standard, Express, and Urgent processing tiers", 4, true, "Visa Processing", "[\r\n    {\"name\":\"Standard Processing\",\"sortOrder\":1,\"notes\":\"5-7 working days\"},\r\n    {\"name\":\"Express Processing\",\"sortOrder\":2,\"notes\":\"2-3 working days\"},\r\n    {\"name\":\"Urgent Processing\",\"sortOrder\":3,\"notes\":\"24-48 hours\"}\r\n]" }
                });

            migrationBuilder.InsertData(
                table: "RateCategories",
                columns: new[] { "Id", "Capacity", "Code", "Description", "ForType", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, null, "ECO", null, 1, true, "Economy Class", 1 },
                    { 2, null, "PRM", null, 1, true, "Premium Economy", 2 },
                    { 3, null, "BUS", null, 1, true, "Business Class", 3 },
                    { 4, null, "FST", null, 1, true, "First Class", 4 },
                    { 5, null, "ADT", "12+ years", 2, true, "Adult", 1 },
                    { 6, null, "CHD", "2-11 years", 2, true, "Child", 2 },
                    { 7, null, "INF", "0-2 years", 2, true, "Infant", 3 },
                    { 8, null, "SNR", "60+ years", 2, true, "Senior", 4 },
                    { 9, null, "PVT", "Exclusive private tour", 2, true, "Private Tour", 5 },
                    { 10, 3, "SDN", "Standard sedan car", 3, true, "Sedan", 1 },
                    { 11, 5, "SUV", "Sport utility vehicle", 3, true, "SUV", 2 },
                    { 12, 7, "VAN", "Passenger van", 3, true, "Van", 3 },
                    { 13, 14, "MNB", "Mini coach", 3, true, "Minibus", 4 },
                    { 14, 45, "BUS", "Full-size coach bus", 3, true, "Coach", 5 },
                    { 15, 3, "LUX", "Premium luxury vehicle", 3, true, "Luxury", 6 },
                    { 16, null, "STD", "Normal processing (5-7 days)", 4, true, "Standard", 1 },
                    { 17, null, "EXP", "Fast processing (2-3 days)", 4, true, "Express", 2 },
                    { 18, null, "URG", "Rush processing (24-48 hours)", 4, true, "Urgent", 3 },
                    { 19, null, "VIP", "Premium concierge service", 4, true, "VIP Service", 4 }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Code", "Description", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "SGL", null, true, "Single Room", 1 },
                    { 2, "DBL", null, true, "Double Room", 2 },
                    { 3, "TWN", null, true, "Twin Room", 3 },
                    { 4, "TRP", null, true, "Triple Room", 4 },
                    { 5, "QAD", null, true, "Quad Room", 5 },
                    { 6, "STE", null, true, "Suite", 6 },
                    { 7, "FAM", null, true, "Family Room", 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_BookingId",
                table: "BookingItems",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_SupplierId",
                table: "BookingItems",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ClientId",
                table: "Bookings",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CreatedById",
                table: "Bookings",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ModifiedById",
                table: "Bookings",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_QuoteId",
                table: "Bookings",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_CreatedByUserId",
                table: "Clients",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Email",
                table: "Clients",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ModifiedByUserId",
                table: "Clients",
                column: "ModifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_Code",
                table: "Currencies",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_Name",
                table: "Destinations",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_DestinationId",
                table: "InventoryItems",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_SupplierId",
                table: "InventoryItems",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlans_Code",
                table: "MealPlans",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuoteEmailLogs_QuoteId",
                table: "QuoteEmailLogs",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteEmailLogs_SentByUserId",
                table: "QuoteEmailLogs",
                column: "SentByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteLineItems_InventoryItemId",
                table: "QuoteLineItems",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteLineItems_QuoteId",
                table: "QuoteLineItems",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteRateCards_QuoteId",
                table: "QuoteRateCards",
                column: "QuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteRateCards_RateCardId",
                table: "QuoteRateCards",
                column: "RateCardId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ClientId",
                table: "Quotes",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_CreatedById",
                table: "Quotes",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ModifiedById",
                table: "Quotes",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ReferenceNumber",
                table: "Quotes",
                column: "ReferenceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuoteVersions_CreatedByUserId",
                table: "QuoteVersions",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QuoteVersions_QuoteId_VersionNumber",
                table: "QuoteVersions",
                columns: new[] { "QuoteId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RateCards_CreatedById",
                table: "RateCards",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_RateCards_DefaultMealPlanId",
                table: "RateCards",
                column: "DefaultMealPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_RateCards_InventoryItemId",
                table: "RateCards",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RateCards_ModifiedById",
                table: "RateCards",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_RateCategories_ForType_Code",
                table: "RateCategories",
                columns: new[] { "ForType", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RateSeasons_RateCardId",
                table: "RateSeasons",
                column: "RateCardId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_MealPlanId",
                table: "RoomRates",
                column: "MealPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_RateCategoryId",
                table: "RoomRates",
                column: "RateCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_RateSeasonId",
                table: "RoomRates",
                column: "RateSeasonId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomRates_RoomTypeId",
                table: "RoomRates",
                column: "RoomTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypes_Name",
                table: "RoomTypes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_Name",
                table: "Suppliers",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgencySettings");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BookingItems");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropTable(
                name: "QuoteEmailLogs");

            migrationBuilder.DropTable(
                name: "QuoteLineItems");

            migrationBuilder.DropTable(
                name: "QuoteRateCards");

            migrationBuilder.DropTable(
                name: "QuoteVersions");

            migrationBuilder.DropTable(
                name: "RateCardTemplates");

            migrationBuilder.DropTable(
                name: "RoomRates");

            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "RateCategories");

            migrationBuilder.DropTable(
                name: "RateSeasons");

            migrationBuilder.DropTable(
                name: "RoomTypes");

            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.DropTable(
                name: "RateCards");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "InventoryItems");

            migrationBuilder.DropTable(
                name: "MealPlans");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Destinations");

            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}
