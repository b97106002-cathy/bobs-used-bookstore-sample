using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookstore.Data.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Sub = table.Column<string>(type: "TEXT", nullable: false),
                    Username = table.Column<string>(type: "TEXT", nullable: true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: true),
                    LastName = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Phone = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataType = table.Column<int>(type: "INTEGER", nullable: false),
                    Text = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCart",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CorrelationId = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCart", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Address",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AddressLine1 = table.Column<string>(type: "TEXT", nullable: false),
                    AddressLine2 = table.Column<string>(type: "TEXT", nullable: true),
                    City = table.Column<string>(type: "TEXT", nullable: false),
                    State = table.Column<string>(type: "TEXT", nullable: false),
                    Country = table.Column<string>(type: "TEXT", nullable: false),
                    ZipCode = table.Column<string>(type: "TEXT", nullable: false),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Address", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Address_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Book",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Author = table.Column<string>(type: "TEXT", nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: true),
                    ISBN = table.Column<string>(type: "TEXT", nullable: false),
                    PublisherId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    GenreId = table.Column<int>(type: "INTEGER", nullable: false),
                    ConditionId = table.Column<int>(type: "INTEGER", nullable: false),
                    CoverImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Summary = table.Column<string>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Book_ReferenceData_BookTypeId",
                        column: x => x.BookTypeId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Book_ReferenceData_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Book_ReferenceData_GenreId",
                        column: x => x.GenreId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Book_ReferenceData_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Offer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Author = table.Column<string>(type: "TEXT", nullable: false),
                    ISBN = table.Column<string>(type: "TEXT", nullable: false),
                    BookName = table.Column<string>(type: "TEXT", nullable: false),
                    FrontUrl = table.Column<string>(type: "TEXT", nullable: true),
                    GenreId = table.Column<int>(type: "INTEGER", nullable: false),
                    ConditionId = table.Column<int>(type: "INTEGER", nullable: false),
                    PublisherId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Summary = table.Column<string>(type: "TEXT", nullable: true),
                    OfferStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Offer_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Offer_ReferenceData_BookTypeId",
                        column: x => x.BookTypeId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Offer_ReferenceData_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Offer_ReferenceData_GenreId",
                        column: x => x.GenreId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Offer_ReferenceData_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "ReferenceData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    AddressId = table.Column<int>(type: "INTEGER", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    OrderStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Address_AddressId",
                        column: x => x.AddressId,
                        principalTable: "Address",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ShoppingCartId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    WantToBuy = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartItem_Book_BookId",
                        column: x => x.BookId,
                        principalTable: "Book",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShoppingCartItem_ShoppingCart_ShoppingCartId",
                        column: x => x.ShoppingCartId,
                        principalTable: "ShoppingCart",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "BLOB", rowVersion: true, nullable: true, defaultValue: new byte[0])
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItem_Book_BookId",
                        column: x => x.BookId,
                        principalTable: "Book",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItem_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 1, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9150), 2, "Hardcover", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9150) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 2, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 2, "Trade Paperback", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 3, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 2, "Mass Market Paperback", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 4, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 1, "New", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 5, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 1, "Like New", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 6, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 1, "Good", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 7, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 1, "Acceptable", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 8, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "Biographies", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 9, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "Children's Books", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 10, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "History", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 11, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "Literature & Fiction", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 12, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "Mystery, Thriller & Suspense", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 13, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "Science Fiction & Fantasy", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 14, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 3, "Travel", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 15, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 0, "Arcadia Books", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 16, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 0, "Astral Publishing", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 17, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 0, "Moonlight Publishing", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 18, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 0, "Dreamscape Press", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 19, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9160), 0, "Enchanted Library", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 20, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170), 0, "Fantasia House", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 21, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170), 0, "Horizon Books", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 22, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170), 0, "Infinity Press", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 23, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170), 0, "Paradigm Publishing", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170) });

            migrationBuilder.InsertData(
                table: "ReferenceData",
                columns: new[] { "Id", "CreatedBy", "CreatedOn", "DataType", "Text", "UpdatedOn" },
                values: new object[] { 24, "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170), 0, "Aurora Publishing", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9170) });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 1, "Li Juan", 1, 5, "/images/coverimages/apocalypse.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9220), 13, "6556784356", "2020: The Apocalypse", 10.95m, 15, 25, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9220), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 2, "Nikki Wolf", 1, 6, "/images/coverimages/childrenofiron.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 11, "7665438976", "Children Of Iron", 13.95m, 16, 3, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 3, "Richard Roe", 1, 5, "/images/coverimages/goldinthedark.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 13, "5442280765", "Gold In The Dark", 6.50m, 17, 10, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 4, "Pat Candella", 2, 7, "/images/coverimages/leaguesofsmoke.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 11, "4556789542", "Leagues Of Smoke", 3m, 18, 1, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 5, "Carlos Salazar", 2, 5, "/images/coverimages/alonewiththestars.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 12, "4563358087", "Alone With The Stars", 15.95m, 19, 5, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 6, "Terri Whitlock", 1, 6, "/images/coverimages/girlinthepolaroid.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 12, "2354435678", "The Girl In The Polaroid", 8.25m, 20, 2, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 7, "Mary Major", 2, 5, "/images/coverimages/1001jokes.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 11, "6554789632", "1001 Jokes", 13.95m, 21, 7, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.InsertData(
                table: "Book",
                columns: new[] { "Id", "Author", "BookTypeId", "ConditionId", "CoverImageUrl", "CreatedBy", "CreatedOn", "GenreId", "ISBN", "Name", "Price", "PublisherId", "Quantity", "Summary", "UpdatedOn", "Year" },
                values: new object[] { 8, "Mateo Jackson", 3, 7, "/images/coverimages/mysearchformeaning.png", "System", new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), 8, "4558786554", "My Search For Meaning", 5m, 22, 15, null, new DateTime(2026, 1, 5, 4, 40, 7, 564, DateTimeKind.Utc).AddTicks(9230), null });

            migrationBuilder.CreateIndex(
                name: "IX_Address_CustomerId",
                table: "Address",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_BookTypeId",
                table: "Book",
                column: "BookTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_ConditionId",
                table: "Book",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_GenreId",
                table: "Book",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_PublisherId",
                table: "Book",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Sub",
                table: "Customer",
                column: "Sub",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Offer_BookTypeId",
                table: "Offer",
                column: "BookTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Offer_ConditionId",
                table: "Offer",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Offer_CustomerId",
                table: "Offer",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Offer_GenreId",
                table: "Offer",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Offer_PublisherId",
                table: "Offer",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_BookId",
                table: "OrderItem",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_OrderId",
                table: "OrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AddressId",
                table: "Orders",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartItem_BookId",
                table: "ShoppingCartItem",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartItem_ShoppingCartId",
                table: "ShoppingCartItem",
                column: "ShoppingCartId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Offer");

            migrationBuilder.DropTable(
                name: "OrderItem");

            migrationBuilder.DropTable(
                name: "ShoppingCartItem");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Book");

            migrationBuilder.DropTable(
                name: "ShoppingCart");

            migrationBuilder.DropTable(
                name: "Address");

            migrationBuilder.DropTable(
                name: "ReferenceData");

            migrationBuilder.DropTable(
                name: "Customer");
        }
    }
}
