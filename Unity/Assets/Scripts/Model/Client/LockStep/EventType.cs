namespace ET.Client
{
    public struct LSSceneChangeStart
    {
        public Room Room;
    }
    
    public struct LSSceneInitFinish
    {
    }

    public static class LSLobbyButtonTextHelper
    {
        public static System.Action<string> SetText;
    }

  
    
}