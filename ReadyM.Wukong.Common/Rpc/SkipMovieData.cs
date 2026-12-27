using ReadyM.Api.Multiplayer.Generators;
using ReadyM.Api.Multiplayer.Serialization;

namespace ReadyM.Wukong.Common.Rpc;

/// <summary>
/// Data structure for the RPC which is used to vote on skipping a cutscene in the game.
/// </summary>
[DeriveINetworkSerializable]
public partial struct SkipMovieData(
    int sequenceId,
    int waitingPlayers,
    int allPlayers) : INetworkSerializable
{
    public int SequenceId = sequenceId;
    public int WaitingPlayers = waitingPlayers;
    public int AllPlayers = allPlayers;
}