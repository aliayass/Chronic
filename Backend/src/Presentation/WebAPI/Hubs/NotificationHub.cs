using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Chronic.WebAPI.Hubs;

/// <summary>
/// Sunucudan kullanıcıya bildirim kanalı. İstemciler yalnızca dinler;
/// bildirim göndermek için sunucu tarafında IHubContext&lt;NotificationHub&gt; kullanılır.
/// </summary>
[Authorize]
public class NotificationHub : Hub
{
}
