using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MosqueWebApp.Migrations
{
    /// <inheritdoc />
    public partial class DisableCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_CommentLike_AspNetUsers_UserId",
                table: "CommentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_CommentLike_ContentInteractions_CommentId",
                table: "CommentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentCategory_ContentCategory_ParentCategoryId",
                table: "ContentCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentInteractions_AspNetUsers_UserId",
                table: "ContentInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentInteractions_ContentInteractions_ParentCommentId",
                table: "ContentInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentInteractions_SpiritualContents_ContentId",
                table: "ContentInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentLike_AspNetUsers_UserId",
                table: "ContentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentLike_SpiritualContents_ContentId",
                table: "ContentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_AspNetUsers_UserId",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_Categories_CategoryId",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_Mosques_MosqueId",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Mosques_MosqueId",
                table: "Equipment");

            migrationBuilder.DropForeignKey(
                name: "FK_EventRegistrations_AspNetUsers_UserId",
                table: "EventRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_EventRegistrations_Events_EventId",
                table: "EventRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_EventCategory_CategoryId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Mosques_MosqueId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequest_Equipment_EquipmentId",
                table: "MaintenanceRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_MosqueAdmins_AspNetUsers_UserId",
                table: "MosqueAdmins");

            migrationBuilder.DropForeignKey(
                name: "FK_MosqueAdmins_Mosques_MosqueId",
                table: "MosqueAdmins");

            migrationBuilder.DropForeignKey(
                name: "FK_MosqueService_Mosques_MosqueId",
                table: "MosqueService");

            migrationBuilder.DropForeignKey(
                name: "FK_PrayerTimes_Mosques_MosqueId",
                table: "PrayerTimes");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_AspNetUsers_AuthorId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_ContentCategory_CategoryId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_Mosques_MosqueId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_SpiritualContents_ParentContentId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProfiles_AspNetUsers_UserId",
                table: "UserProfiles");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommentLike_AspNetUsers_UserId",
                table: "CommentLike",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CommentLike_ContentInteractions_CommentId",
                table: "CommentLike",
                column: "CommentId",
                principalTable: "ContentInteractions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentCategory_ContentCategory_ParentCategoryId",
                table: "ContentCategory",
                column: "ParentCategoryId",
                principalTable: "ContentCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentInteractions_AspNetUsers_UserId",
                table: "ContentInteractions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentInteractions_ContentInteractions_ParentCommentId",
                table: "ContentInteractions",
                column: "ParentCommentId",
                principalTable: "ContentInteractions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentInteractions_SpiritualContents_ContentId",
                table: "ContentInteractions",
                column: "ContentId",
                principalTable: "SpiritualContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentLike_AspNetUsers_UserId",
                table: "ContentLike",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentLike_SpiritualContents_ContentId",
                table: "ContentLike",
                column: "ContentId",
                principalTable: "SpiritualContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_AspNetUsers_UserId",
                table: "Donations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_Categories_CategoryId",
                table: "Donations",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_Mosques_MosqueId",
                table: "Donations",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Mosques_MosqueId",
                table: "Equipment",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventRegistrations_AspNetUsers_UserId",
                table: "EventRegistrations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventRegistrations_Events_EventId",
                table: "EventRegistrations",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_EventCategory_CategoryId",
                table: "Events",
                column: "CategoryId",
                principalTable: "EventCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Mosques_MosqueId",
                table: "Events",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequest_Equipment_EquipmentId",
                table: "MaintenanceRequest",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MosqueAdmins_AspNetUsers_UserId",
                table: "MosqueAdmins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MosqueAdmins_Mosques_MosqueId",
                table: "MosqueAdmins",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MosqueService_Mosques_MosqueId",
                table: "MosqueService",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrayerTimes_Mosques_MosqueId",
                table: "PrayerTimes",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_AspNetUsers_AuthorId",
                table: "SpiritualContents",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_ContentCategory_CategoryId",
                table: "SpiritualContents",
                column: "CategoryId",
                principalTable: "ContentCategory",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_Mosques_MosqueId",
                table: "SpiritualContents",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_SpiritualContents_ParentContentId",
                table: "SpiritualContents",
                column: "ParentContentId",
                principalTable: "SpiritualContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfiles_AspNetUsers_UserId",
                table: "UserProfiles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_CommentLike_AspNetUsers_UserId",
                table: "CommentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_CommentLike_ContentInteractions_CommentId",
                table: "CommentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentCategory_ContentCategory_ParentCategoryId",
                table: "ContentCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentInteractions_AspNetUsers_UserId",
                table: "ContentInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentInteractions_ContentInteractions_ParentCommentId",
                table: "ContentInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentInteractions_SpiritualContents_ContentId",
                table: "ContentInteractions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentLike_AspNetUsers_UserId",
                table: "ContentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_ContentLike_SpiritualContents_ContentId",
                table: "ContentLike");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_AspNetUsers_UserId",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_Categories_CategoryId",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_Mosques_MosqueId",
                table: "Donations");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipment_Mosques_MosqueId",
                table: "Equipment");

            migrationBuilder.DropForeignKey(
                name: "FK_EventRegistrations_AspNetUsers_UserId",
                table: "EventRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_EventRegistrations_Events_EventId",
                table: "EventRegistrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_EventCategory_CategoryId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Mosques_MosqueId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequest_Equipment_EquipmentId",
                table: "MaintenanceRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_MosqueAdmins_AspNetUsers_UserId",
                table: "MosqueAdmins");

            migrationBuilder.DropForeignKey(
                name: "FK_MosqueAdmins_Mosques_MosqueId",
                table: "MosqueAdmins");

            migrationBuilder.DropForeignKey(
                name: "FK_MosqueService_Mosques_MosqueId",
                table: "MosqueService");

            migrationBuilder.DropForeignKey(
                name: "FK_PrayerTimes_Mosques_MosqueId",
                table: "PrayerTimes");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_AspNetUsers_AuthorId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_ContentCategory_CategoryId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_Mosques_MosqueId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_SpiritualContents_SpiritualContents_ParentContentId",
                table: "SpiritualContents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProfiles_AspNetUsers_UserId",
                table: "UserProfiles");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommentLike_AspNetUsers_UserId",
                table: "CommentLike",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CommentLike_ContentInteractions_CommentId",
                table: "CommentLike",
                column: "CommentId",
                principalTable: "ContentInteractions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentCategory_ContentCategory_ParentCategoryId",
                table: "ContentCategory",
                column: "ParentCategoryId",
                principalTable: "ContentCategory",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentInteractions_AspNetUsers_UserId",
                table: "ContentInteractions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentInteractions_ContentInteractions_ParentCommentId",
                table: "ContentInteractions",
                column: "ParentCommentId",
                principalTable: "ContentInteractions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentInteractions_SpiritualContents_ContentId",
                table: "ContentInteractions",
                column: "ContentId",
                principalTable: "SpiritualContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentLike_AspNetUsers_UserId",
                table: "ContentLike",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContentLike_SpiritualContents_ContentId",
                table: "ContentLike",
                column: "ContentId",
                principalTable: "SpiritualContents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_AspNetUsers_UserId",
                table: "Donations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_Categories_CategoryId",
                table: "Donations",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_Mosques_MosqueId",
                table: "Donations",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipment_Mosques_MosqueId",
                table: "Equipment",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventRegistrations_AspNetUsers_UserId",
                table: "EventRegistrations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventRegistrations_Events_EventId",
                table: "EventRegistrations",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_EventCategory_CategoryId",
                table: "Events",
                column: "CategoryId",
                principalTable: "EventCategory",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Mosques_MosqueId",
                table: "Events",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequest_Equipment_EquipmentId",
                table: "MaintenanceRequest",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MosqueAdmins_AspNetUsers_UserId",
                table: "MosqueAdmins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MosqueAdmins_Mosques_MosqueId",
                table: "MosqueAdmins",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MosqueService_Mosques_MosqueId",
                table: "MosqueService",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PrayerTimes_Mosques_MosqueId",
                table: "PrayerTimes",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_AspNetUsers_AuthorId",
                table: "SpiritualContents",
                column: "AuthorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_ContentCategory_CategoryId",
                table: "SpiritualContents",
                column: "CategoryId",
                principalTable: "ContentCategory",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_Mosques_MosqueId",
                table: "SpiritualContents",
                column: "MosqueId",
                principalTable: "Mosques",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpiritualContents_SpiritualContents_ParentContentId",
                table: "SpiritualContents",
                column: "ParentContentId",
                principalTable: "SpiritualContents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProfiles_AspNetUsers_UserId",
                table: "UserProfiles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
