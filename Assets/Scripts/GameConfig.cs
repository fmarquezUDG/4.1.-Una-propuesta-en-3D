public static class GameConfig
{
    public static int dificultad = 0;

    public static UnityEngine.Color GetSafeColor()
    {
        switch (dificultad)
        {
            case 0: return new UnityEngine.Color(0.31f, 0.76f, 0.97f);
            case 1: return new UnityEngine.Color(0.56f, 0.93f, 0.56f);
            case 2: return new UnityEngine.Color(0.98f, 0.84f, 0.27f);
            default: return UnityEngine.Color.white;
        }
    }
}