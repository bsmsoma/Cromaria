using UnityEngine;

public enum InkColor
{
    Vermelho,
    Verde,
    Azul
}

public static class RegrasTinta
{
    // O monstro só é ferido por tinta da mesma cor que ele
    public static bool Vence(InkColor corAtaque, InkColor corAlvo)
    {
        return corAtaque == corAlvo;
    }

    public static Color ParaCorUnity(InkColor tinta)
    {
        if (tinta == InkColor.Vermelho) return new Color(0.95f, 0.25f, 0.25f);
        if (tinta == InkColor.Verde) return new Color(0.25f, 0.85f, 0.40f);
        if (tinta == InkColor.Azul) return new Color(0.25f, 0.55f, 0.95f);
        return Color.white;
    }
}