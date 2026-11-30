using System;

public enum RTSGameResult
{
    None,
    PlayerVictory,
    EnemyVictory
}

/// <summary>
/// 纯本地胜负状态。原网络 GameOverManager 的本地替代。
/// </summary>
public static class GameState
{
    public static RTSGameResult Result { get; private set; }
    public static bool IsOver { get { return Result != RTSGameResult.None; } }

    public static event Action<RTSGameResult> OnGameOver;

    public static void Reset()
    {
        Result = RTSGameResult.None;
    }

    public static void TriggerPlayerDefeated()
    {
        Trigger(RTSGameResult.EnemyVictory);
    }

    public static void TriggerEnemyDefeated()
    {
        Trigger(RTSGameResult.PlayerVictory);
    }

    private static void Trigger(RTSGameResult result)
    {
        if (IsOver) return;
        Result = result;
        OnGameOver?.Invoke(result);
    }
}
