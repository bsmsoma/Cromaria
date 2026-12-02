using UnityEngine;

public enum InkColor
{
    Vermelho,
    Verde,
    Azul
}

public static class RegrasTinta
{
    // Vermelho vence Verde | Verde vence Azul | Azul vence Vermelho
    public static bool Vence(InkColor corAtaque, InkColor corAlvo)
    {
        return (corAtaque == InkColor.Vermelho && corAlvo == InkColor.Verde)
            || (corAtaque == InkColor.Verde && corAlvo == InkColor.Azul)
            || (corAtaque == InkColor.Azul && corAlvo == InkColor.Vermelho);
    }

    public static Color ParaCorUnity(InkColor tinta)
    {
        if (tinta == InkColor.Vermelho) return new Color(0.95f, 0.25f, 0.25f);
        if (tinta == InkColor.Verde) return new Color(0.25f, 0.85f, 0.40f);
        if (tinta == InkColor.Azul) return new Color(0.25f, 0.55f, 0.95f);
        return Color.white;
    }
}