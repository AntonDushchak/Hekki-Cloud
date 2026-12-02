using HekkiCloud.Application.Access;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;

namespace HekkiCloud.Infrastructure.Persistence
{
    public class AccessInterceptor(IAccessContext access) : DbConnectionInterceptor
    {
        private const string ConfigCommand = "SELECT set_config('app.club_id', @club, false), set_config('app.platform', @platform, false)";

        public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
        {
            using var command = connection.CreateCommand();

            command.CommandText = ConfigCommand;

            SetConfigCommand(command);

            command.ExecuteNonQuery();
        }

        public async override Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            await using var command = connection.CreateCommand();

            command.CommandText = ConfigCommand;

            SetConfigCommand(command);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        private void SetConfigCommand(DbCommand command)
        {
            var clubParameter = command.CreateParameter();
            clubParameter.ParameterName = "@club";
            clubParameter.Value = access.ClubId?.ToString() ?? string.Empty;

            var platformParameter = command.CreateParameter();
            platformParameter.ParameterName = "@platform";
            platformParameter.Value = access.IsPlatform ? "on" : "";

            command.Parameters.Add(clubParameter);
            command.Parameters.Add(platformParameter);
        }
    }
}
