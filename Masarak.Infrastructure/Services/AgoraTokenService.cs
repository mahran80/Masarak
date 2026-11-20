using System;
using AgoraIO.Media;
using Masarak.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Masarak.Infrastructure.Services
{
    public class AgoraTokenService : IAgoraTokenService
    {
        private readonly string _appId;
        private readonly string _appCertificate;

        public string AppId => _appId;

        public AgoraTokenService(IConfiguration configuration)
        {
            _appId = configuration["Agora:AppId"] ?? throw new ArgumentNullException("Agora:AppId");
            _appCertificate = configuration["Agora:AppCertificate"] ?? throw new ArgumentNullException("Agora:AppCertificate");
        }

        public string GenerateRtcToken(string channelName, string uid, string role = "publisher", int expireTimeInSeconds = 3600)
        {
            uint privilegeExpiredTs = (uint)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() + expireTimeInSeconds);
            bool isPublisher = role.Equals("publisher", StringComparison.OrdinalIgnoreCase);

            var token = new AccessToken(_appId, _appCertificate, channelName, uid ?? "");
            token.AddPrivilege(Privileges.kJoinChannel, privilegeExpiredTs);

            if (isPublisher)
            {
                token.AddPrivilege(Privileges.kPublishAudioStream, privilegeExpiredTs);
                token.AddPrivilege(Privileges.kPublishVideoStream, privilegeExpiredTs);
                token.AddPrivilege(Privileges.kPublishDataStream, privilegeExpiredTs);
            }

            return token.Build();
        }
    }
}
