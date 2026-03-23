using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Announcements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LinkUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CallToActionText = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Announcements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AccentColorHex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HowDoIItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LinkUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsHighlighted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HowDoIItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImageGalleryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageGalleryItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NewsArticles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LinkUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsArticles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuickLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IconKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LinkUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuickLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TemplateItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemplateItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VideoGalleryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoGalleryItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Announcements",
                columns: new[] { "Id", "CallToActionText", "ImageUrl", "LinkUrl", "PublishedAt", "SortOrder", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, "Read More", "https://images.unsplash.com/photo-1516321318423-f06f85e504b3", "/announcements/1", new DateTime(2026, 3, 20, 8, 0, 0, 0, DateTimeKind.Utc), 1, "New Workday Learn gives older at-risk, contractor assigning dashboard at all levels of admin adequacy, and one intelligent search and content support.", "New Learning System Is Live" },
                    { 2, "Read More", "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee", "/announcements/2", new DateTime(2026, 3, 18, 8, 0, 0, 0, DateTimeKind.Utc), 2, "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", "Maintenance" },
                    { 3, "Read More", "https://images.unsplash.com/photo-1517048676732-d65bc937f952", "/announcements/3", new DateTime(2026, 3, 16, 8, 0, 0, 0, DateTimeKind.Utc), 3, "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", "Maintenance" },
                    { 4, "Read More", "https://images.unsplash.com/photo-1497366754035-f200968a6e72", "/announcements/4", new DateTime(2026, 3, 14, 8, 0, 0, 0, DateTimeKind.Utc), 4, "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", "Maintenance" }
                });

            migrationBuilder.InsertData(
                table: "DocumentItems",
                columns: new[] { "Id", "Category", "FileUrl", "IconKey", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, "Policy", "/documents/policy-1.pdf", "policy", 1, "Policy 1" },
                    { 2, "Policy", "/documents/policy-2.pdf", "policy", 2, "Policy 2" },
                    { 3, "Policy", "/documents/policy-4.pdf", "policy", 3, "Policy 4" },
                    { 4, "Policy", "/documents/policy-5.pdf", "policy", 4, "Policy 5" },
                    { 5, "SOP", "/documents/shared-script.pdf", "sop", 1, "Shared Script" },
                    { 6, "SOP", "/documents/app-introduction.pdf", "sop", 2, "App Introduction" },
                    { 7, "SOP", "/documents/incident.pdf", "sop", 3, "Incident" },
                    { 8, "SOP", "/documents/training.pdf", "sop", 4, "Training" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "AccentColorHex", "EndTime", "EventDate", "Location", "SortOrder", "StartTime", "Title" },
                values: new object[,]
                {
                    { 1, "#7CCB96", new TimeOnly(11, 0, 0), new DateOnly(2026, 4, 1), "Main Hall", 1, new TimeOnly(8, 30, 0), "Register Portal" },
                    { 2, "#8AD0CA", new TimeOnly(11, 0, 0), new DateOnly(2026, 4, 2), "Factory A", 2, new TimeOnly(8, 30, 0), "Maintenance" },
                    { 3, "#B3E5CF", new TimeOnly(11, 0, 0), new DateOnly(2026, 4, 3), "Factory B", 3, new TimeOnly(8, 30, 0), "Maintenance" },
                    { 4, "#D3EFE4", new TimeOnly(11, 0, 0), new DateOnly(2026, 4, 4), "Training Room", 4, new TimeOnly(8, 30, 0), "Maintenance" }
                });

            migrationBuilder.InsertData(
                table: "HowDoIItems",
                columns: new[] { "Id", "IsHighlighted", "LinkUrl", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, false, "/help/1", 1, "Find Question" },
                    { 2, false, "/help/2", 2, "Learn login user email" },
                    { 3, false, "/help/3", 3, "Learn user profile" },
                    { 4, true, "/help/4", 4, "Customize dashboard: Bulk dashboard" },
                    { 5, false, "/help/5", 5, "Learn open ticket if email" },
                    { 6, false, "/help/6", 6, "Learn open ticket if name" },
                    { 7, false, "/help/7", 7, "Learn open ticket if email" },
                    { 8, false, "/help/8", 8, "Learn question or email" },
                    { 9, false, "/help/9", 9, "Learn any question or email" }
                });

            migrationBuilder.InsertData(
                table: "ImageGalleryItems",
                columns: new[] { "Id", "ImageUrl", "SortOrder", "ThumbnailUrl", "Title" },
                values: new object[,]
                {
                    { 1, "https://images.unsplash.com/photo-1516321318423-f06f85e504b3", 1, "https://images.unsplash.com/photo-1516321318423-f06f85e504b3", "Image 1" },
                    { 2, "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee", 2, "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee", "Image 2" },
                    { 3, "https://images.unsplash.com/photo-1517048676732-d65bc937f952", 3, "https://images.unsplash.com/photo-1517048676732-d65bc937f952", "Image 3" },
                    { 4, "https://images.unsplash.com/photo-1497366754035-f200968a6e72", 4, "https://images.unsplash.com/photo-1497366754035-f200968a6e72", "Image 4" }
                });

            migrationBuilder.InsertData(
                table: "NewsArticles",
                columns: new[] { "Id", "ImageUrl", "LinkUrl", "PublishedAt", "SortOrder", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, "https://images.unsplash.com/photo-1505751172876-fa1923c5c528", "/news/1", new DateTime(2026, 3, 21, 8, 0, 0, 0, DateTimeKind.Utc), 1, "New Workday Learn gives older at-risk, contractor assigning dashboard at all levels of admin adequacy, and one intelligent search and content support.", "Tomorrow Healthy Check" },
                    { 2, "https://images.unsplash.com/photo-1450101499163-c8848c66ca85", "/news/2", new DateTime(2026, 3, 19, 8, 0, 0, 0, DateTimeKind.Utc), 2, "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", "Air conditioning is broken" },
                    { 3, "https://images.unsplash.com/photo-1517836357463-d25dfeac3438", "/news/3", new DateTime(2026, 3, 17, 8, 0, 0, 0, DateTimeKind.Utc), 3, "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", "Keep Running" },
                    { 4, "https://images.unsplash.com/photo-1584515933487-779824d29309", "/news/4", new DateTime(2026, 3, 15, 8, 0, 0, 0, DateTimeKind.Utc), 4, "Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.", "Temperature above 37.3C need to report" }
                });

            migrationBuilder.InsertData(
                table: "QuickLinks",
                columns: new[] { "Id", "IconKey", "LinkUrl", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, "drop", "/quick-links/hrms", 1, "HRMS" },
                    { 2, "grid", "/quick-links/orgchart", 2, "OrgChart" },
                    { 3, "menu", "/quick-links/time-sheet", 3, "Time Sheet" },
                    { 4, "globe", "/quick-links/global-sales", 4, "Global Sales" },
                    { 5, "calendar", "/quick-links/holiday", 5, "Holiday" },
                    { 6, "leaf", "/quick-links/benefit", 6, "Benefit" },
                    { 7, "building", "/quick-links/service-desk", 7, "Service Desk" },
                    { 8, "truck", "/quick-links/truck", 8, "Truck" },
                    { 9, "bulb", "/quick-links/idea", 9, "Idea" }
                });

            migrationBuilder.InsertData(
                table: "TemplateItems",
                columns: new[] { "Id", "Category", "FileUrl", "IconKey", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, "Corporate Template", "/templates/template-1.pptx", "template", 1, "Template 1" },
                    { 2, "Corporate Template", "/templates/template-2.pptx", "template", 2, "Template 2" },
                    { 3, "Corporate Template", "/templates/template-3.pptx", "template", 3, "Template 3" },
                    { 4, "Report", "/reports/report-1.xlsx", "report", 1, "Report 1" },
                    { 5, "Report", "/reports/report-2.xlsx", "report", 2, "Report 2" },
                    { 6, "Report", "/reports/report-3.xlsx", "report", 3, "Report 3" },
                    { 7, "Slider", "/sliders/slider-1.pptx", "slider", 1, "Template 1" },
                    { 8, "Slider", "/sliders/slider-2.pptx", "slider", 2, "Template 2" },
                    { 9, "Slider", "/sliders/slider-3.pptx", "slider", 3, "Template 3" }
                });

            migrationBuilder.InsertData(
                table: "VideoGalleryItems",
                columns: new[] { "Id", "SortOrder", "ThumbnailUrl", "Title", "VideoUrl" },
                values: new object[,]
                {
                    { 1, 1, "https://images.unsplash.com/photo-1492691527719-9d1e07e534b4", "Video 1", "https://example.com/videos/1" },
                    { 2, 2, "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429", "Video 2", "https://example.com/videos/2" },
                    { 3, 3, "https://images.unsplash.com/photo-1516321497487-e288fb19713f", "Video 3", "https://example.com/videos/3" },
                    { 4, 4, "https://images.unsplash.com/photo-1498050108023-c5249f4df085", "Video 4", "https://example.com/videos/4" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_PublishedAt_SortOrder",
                table: "Announcements",
                columns: new[] { "PublishedAt", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_Title",
                table: "Announcements",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentItems_Category_SortOrder",
                table: "DocumentItems",
                columns: new[] { "Category", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentItems_Title",
                table: "DocumentItems",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_Events_EventDate_StartTime",
                table: "Events",
                columns: new[] { "EventDate", "StartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Events_Title",
                table: "Events",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_HowDoIItems_IsHighlighted_SortOrder",
                table: "HowDoIItems",
                columns: new[] { "IsHighlighted", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_HowDoIItems_Title",
                table: "HowDoIItems",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_ImageGalleryItems_SortOrder",
                table: "ImageGalleryItems",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_ImageGalleryItems_Title",
                table: "ImageGalleryItems",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_NewsArticles_PublishedAt_SortOrder",
                table: "NewsArticles",
                columns: new[] { "PublishedAt", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_NewsArticles_Title",
                table: "NewsArticles",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_QuickLinks_SortOrder",
                table: "QuickLinks",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_QuickLinks_Title",
                table: "QuickLinks",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateItems_Category_SortOrder",
                table: "TemplateItems",
                columns: new[] { "Category", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TemplateItems_Title",
                table: "TemplateItems",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_VideoGalleryItems_SortOrder",
                table: "VideoGalleryItems",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_VideoGalleryItems_Title",
                table: "VideoGalleryItems",
                column: "Title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Announcements");

            migrationBuilder.DropTable(
                name: "DocumentItems");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "HowDoIItems");

            migrationBuilder.DropTable(
                name: "ImageGalleryItems");

            migrationBuilder.DropTable(
                name: "NewsArticles");

            migrationBuilder.DropTable(
                name: "QuickLinks");

            migrationBuilder.DropTable(
                name: "TemplateItems");

            migrationBuilder.DropTable(
                name: "VideoGalleryItems");
        }
    }
}
