namespace Masarak.Application.Interfaces
{
    public interface IAgoraTokenService
    {
        string AppId { get; }
        string GenerateRtcToken(string channelName, string uid, string role = "publisher", int expireTimeInSeconds = 3600);
    }
}
