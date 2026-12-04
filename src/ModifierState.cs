using System;

[Flags]
internal enum Modifiers
{
    None = 0,
    Enemies = 1,
    Allies = 2,
    Heroes = 4,
    NonHeroes = 8
}

internal sealed class ModifierState
{
    // Rows are unrestricted, enemies, and allies. Columns are unrestricted, heroes, and non-heroes.
    private static readonly string[,] TargetLabels =
    {
        { "Любые цели", "Герои любой команды", "Существа, кроме героев" },
        { "Вражеские существа", "Вражеские герои", "Вражеские существа, кроме героев" },
        { "Союзные существа", "Союзные герои", "Союзные существа, кроме героев" }
    };

    private Modifiers held;

    public Modifiers Active { get; private set; }

    public ModifierState(Modifiers held = Modifiers.None)
    {
        this.held = held;
    }

    public void OnKey(Modifiers key, bool pressed, bool focused)
    {
        if (!pressed)
        {
            held &= ~key;
            return;
        }

        if (focused)
        {
            Active ^= key & ~held;
        }

        held |= key;
    }

    public void Reset()
    {
        Active = Modifiers.None;
    }

    public static string DescribeTargets(Modifiers active)
    {
        const Modifiers teamMask = Modifiers.Enemies | Modifiers.Allies;
        const Modifiers typeMask = Modifiers.Heroes | Modifiers.NonHeroes;
        Modifiers team = active & teamMask;
        Modifiers type = active & typeMask;
        if (team == teamMask || type == typeMask)
        {
            return "Конфликт фильтров юнитов";
        }

        return TargetLabels[(int)team, (int)type / (int)Modifiers.Heroes];
    }
}
