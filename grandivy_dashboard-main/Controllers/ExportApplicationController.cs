using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using Grandivydashboard.Data;

namespace Grandivydashboard.Controllers
{
    public partial class ExportApplicationController : ExportController
    {
        private readonly ApplicationContext context;
        private readonly AppService service;

        public ExportApplicationController(ApplicationContext context, AppService service)
        {
            this.service = service;
            this.context = context;
        }

        [HttpGet("/export/Application/announcements/csv")]
        [HttpGet("/export/Application/announcements/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAnnouncementsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/announcements/excel")]
        [HttpGet("/export/Application/announcements/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAnnouncementsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/bets/csv")]
        [HttpGet("/export/Application/bets/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetBets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/bets/excel")]
        [HttpGet("/export/Application/bets/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetBets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/betviews/csv")]
        [HttpGet("/export/Application/betviews/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetViewsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetBetViews(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/betviews/excel")]
        [HttpGet("/export/Application/betviews/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetViewsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetBetViews(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/games/csv")]
        [HttpGet("/export/Application/games/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGamesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGames(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/games/excel")]
        [HttpGet("/export/Application/games/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGamesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGames(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/gametables/csv")]
        [HttpGet("/export/Application/gametables/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGameTablesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGameTables(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/gametables/excel")]
        [HttpGet("/export/Application/gametables/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGameTablesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGameTables(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/notifications/csv")]
        [HttpGet("/export/Application/notifications/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportNotificationsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetNotifications(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/notifications/excel")]
        [HttpGet("/export/Application/notifications/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportNotificationsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetNotifications(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/playeractivities/csv")]
        [HttpGet("/export/Application/playeractivities/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerActivitiesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayerActivities(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/playeractivities/excel")]
        [HttpGet("/export/Application/playeractivities/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerActivitiesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayerActivities(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/playerannouncements/csv")]
        [HttpGet("/export/Application/playerannouncements/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerAnnouncementsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayerAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/playerannouncements/excel")]
        [HttpGet("/export/Application/playerannouncements/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerAnnouncementsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayerAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/playerinvitationcodes/csv")]
        [HttpGet("/export/Application/playerinvitationcodes/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerInvitationCodesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayerInvitationCodes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/playerinvitationcodes/excel")]
        [HttpGet("/export/Application/playerinvitationcodes/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerInvitationCodesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayerInvitationCodes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/players/csv")]
        [HttpGet("/export/Application/players/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayersToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayers(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/players/excel")]
        [HttpGet("/export/Application/players/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayersToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayers(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/rooms/csv")]
        [HttpGet("/export/Application/rooms/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoomsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/rooms/excel")]
        [HttpGet("/export/Application/rooms/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoomsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/settings/csv")]
        [HttpGet("/export/Application/settings/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSettingsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetSettings(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/settings/excel")]
        [HttpGet("/export/Application/settings/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSettingsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetSettings(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/subrooms/csv")]
        [HttpGet("/export/Application/subrooms/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSubRoomsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetSubRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/subrooms/excel")]
        [HttpGet("/export/Application/subrooms/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSubRoomsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetSubRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/transactions/csv")]
        [HttpGet("/export/Application/transactions/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTransactionsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTransactions(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/transactions/excel")]
        [HttpGet("/export/Application/transactions/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTransactionsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTransactions(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/wallets/csv")]
        [HttpGet("/export/Application/wallets/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportWalletsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetWallets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/wallets/excel")]
        [HttpGet("/export/Application/wallets/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportWalletsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetWallets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/rounds/csv")]
        [HttpGet("/export/Application/rounds/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoundsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetRounds(), Request.Query, false), fileName);
        }

        [HttpGet("/export/Application/rounds/excel")]
        [HttpGet("/export/Application/rounds/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoundsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetRounds(), Request.Query, false), fileName);
        }
    }
}
