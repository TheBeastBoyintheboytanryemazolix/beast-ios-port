// Compile-time compatibility types for the recovered Android project.
// The original Coatsink matchmaking/server SDK DLL is a Windows executable
// and cannot be passed to Unity's iOS linker. The recovered game scripts
// reference several SDK types only in empty/decompiled method signatures.
// These placeholders allow the iOS player scripts to compile; they do not
// implement matchmaking, Multiplay, or Xbox XSTS functionality.
#if UNITY_EDITOR || UNITY_IOS
using System;

namespace Coatsink.Matchmaker.Data
{
    public class MatchmakingEncryptionModel { }
    public class MatchmakingGameData { }

    // Generic ticket model referenced by recovered matchmaking utility signatures.
    // Placeholder only: the original SDK implementation is unavailable.
    public class MatchmakingTicketModel<TGameData, TPlayerData> { }
}

namespace Coatsink.Matchmaker.Client.Data
{
    public class MatchmakingClientResult
    {
        public enum MatchmakingState
        {
            Unknown
        }
    }
}

namespace Coatsink.Multiplay.Server
{
    public class ServerConfig
    {
        public class Config { }
    }

    public class MultiplayServerCommunicator { }
}

namespace Coatsink.Matchmaker.Contracts
{
    public class MatchProperties { }
}

namespace Coatsink.Multiplay.Client.Xsts
{
    public class XstsResult { }

    public interface IXstsTokenRequest
    {
        void GetXstsToken(string method, string url, Action<XstsResult> onComplete);
    }
}

namespace Coatsink.Multiplay.Client
{
    // Global.cs only stores this SDK component as a serialized MonoBehaviour
    // reference; recovered methods do not invoke its API.
    public class MatchmakingClientMonobehaviour : UnityEngine.MonoBehaviour { }
}

#endif
