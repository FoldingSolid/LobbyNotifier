using System;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace LobbyNotifier.Networking;

internal sealed class RoomEvents : IInRoomCallbacks
{
    private readonly Action<Player, bool> notify;
    public RoomEvents(Action<Player, bool> notify) => this.notify = notify;
    public void OnPlayerEnteredRoom(Player player) => notify(player, true);
    public void OnPlayerLeftRoom(Player player) => notify(player, false);
    public void OnRoomPropertiesUpdate(Hashtable changes) { }
    public void OnPlayerPropertiesUpdate(Player player, Hashtable changes) { }
    public void OnMasterClientSwitched(Player next) { }
}
