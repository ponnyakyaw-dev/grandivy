using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using Grandivydashboard.Data;

namespace Grandivydashboard.Controllers
{
    public partial class ExportAppController : ExportController
    {
        private readonly ApplicationContext context;
        private readonly AppService service;

        public ExportAppController(ApplicationContext context, AppService service)
        {
            this.service = service;
            this.context = context;
        }

        [HttpGet("/export/App/announcements/csv")]
        [HttpGet("/export/App/announcements/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAnnouncementsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/announcements/excel")]
        [HttpGet("/export/App/announcements/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportAnnouncementsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/bets/csv")]
        [HttpGet("/export/App/bets/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetBets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/bets/excel")]
        [HttpGet("/export/App/bets/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetBets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/betviews/csv")]
        [HttpGet("/export/App/betviews/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetViewsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetBetViews(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/betviews/excel")]
        [HttpGet("/export/App/betviews/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportBetViewsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetBetViews(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/games/csv")]
        [HttpGet("/export/App/games/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGamesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGames(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/games/excel")]
        [HttpGet("/export/App/games/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGamesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGames(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/gametables/csv")]
        [HttpGet("/export/App/gametables/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGameTablesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetGameTables(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/gametables/excel")]
        [HttpGet("/export/App/gametables/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportGameTablesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetGameTables(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/notifications/csv")]
        [HttpGet("/export/App/notifications/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportNotificationsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetNotifications(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/notifications/excel")]
        [HttpGet("/export/App/notifications/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportNotificationsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetNotifications(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/playeractivities/csv")]
        [HttpGet("/export/App/playeractivities/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerActivitiesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayerActivities(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/playeractivities/excel")]
        [HttpGet("/export/App/playeractivities/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerActivitiesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayerActivities(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/playerannouncements/csv")]
        [HttpGet("/export/App/playerannouncements/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerAnnouncementsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayerAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/playerannouncements/excel")]
        [HttpGet("/export/App/playerannouncements/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerAnnouncementsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayerAnnouncements(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/playerinvitationcodes/csv")]
        [HttpGet("/export/App/playerinvitationcodes/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerInvitationCodesToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayerInvitationCodes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/playerinvitationcodes/excel")]
        [HttpGet("/export/App/playerinvitationcodes/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayerInvitationCodesToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayerInvitationCodes(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/players/csv")]
        [HttpGet("/export/App/players/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayersToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetPlayers(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/players/excel")]
        [HttpGet("/export/App/players/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportPlayersToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetPlayers(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/rooms/csv")]
        [HttpGet("/export/App/rooms/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoomsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/rooms/excel")]
        [HttpGet("/export/App/rooms/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoomsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/settings/csv")]
        [HttpGet("/export/App/settings/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSettingsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetSettings(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/settings/excel")]
        [HttpGet("/export/App/settings/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSettingsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetSettings(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/subrooms/csv")]
        [HttpGet("/export/App/subrooms/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSubRoomsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetSubRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/subrooms/excel")]
        [HttpGet("/export/App/subrooms/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportSubRoomsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetSubRooms(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/transactions/csv")]
        [HttpGet("/export/App/transactions/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTransactionsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetTransactions(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/transactions/excel")]
        [HttpGet("/export/App/transactions/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportTransactionsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetTransactions(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/wallets/csv")]
        [HttpGet("/export/App/wallets/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportWalletsToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetWallets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/wallets/excel")]
        [HttpGet("/export/App/wallets/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportWalletsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetWallets(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/rounds/csv")]
        [HttpGet("/export/App/rounds/csv(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoundToCSV(string fileName = null)
        {
            return ToCSV(ApplyQuery(await service.GetRounds(), Request.Query, false), fileName);
        }

        [HttpGet("/export/App/rounds/excel")]
        [HttpGet("/export/App/rounds/excel(fileName='{fileName}')")]
        public async Task<FileStreamResult> ExportRoundsToExcel(string fileName = null)
        {
            return ToExcel(ApplyQuery(await service.GetRounds(), Request.Query, false), fileName);
        }
    }
}
