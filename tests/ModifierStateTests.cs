using System;
using System.Drawing;

internal static class ModifierStateTests
{
    private static void Main()
    {
        var state = new ModifierState();
        state.OnKey(Modifiers.Enemies, true, true);
        Expect(Modifiers.Enemies, state);
        state.OnKey(Modifiers.Enemies, true, true);
        Expect(Modifiers.Enemies, state);
        state.OnKey(Modifiers.Heroes, true, true);
        Expect(Modifiers.Enemies | Modifiers.Heroes, state);
        state.OnKey(Modifiers.Enemies, false, true);
        state.OnKey(Modifiers.Enemies, true, true);
        Expect(Modifiers.Heroes, state);

        state.OnKey(Modifiers.Allies, true, false);
        state.OnKey(Modifiers.Allies, true, true);
        Expect(Modifiers.Heroes, state);
        state.OnKey(Modifiers.Allies, false, false);
        state.OnKey(Modifiers.Allies, true, true);
        state.OnKey(Modifiers.NonHeroes, true, true);
        Expect(Modifiers.Allies | Modifiers.Heroes | Modifiers.NonHeroes, state);

        state.Reset();
        state.OnKey(Modifiers.Allies, true, true);
        Expect(Modifiers.None, state);
        state.OnKey(Modifiers.Allies, false, true);
        state.OnKey(Modifiers.Allies, true, true);
        Expect(Modifiers.Allies, state);

        var startup = new ModifierState(Modifiers.NonHeroes);
        startup.OnKey(Modifiers.NonHeroes, true, true);
        Expect(Modifiers.None, startup);
        startup.OnKey(Modifiers.NonHeroes, false, true);
        startup.OnKey(Modifiers.NonHeroes, true, true);
        startup.OnKey(Modifiers.NonHeroes, false, true);
        Expect(Modifiers.NonHeroes, startup);
        CheckTargets();
        CheckLayout();
        Console.WriteLine("Modifier state checks passed.");
    }

    private static void CheckLayout()
    {
        var layout = new OverlayLayout();
        var game = new Rectangle(-1600, 100, 1200, 900);
        ExpectLayout(new Point(-1175, 141), layout.GetLocation(game, layout.PanelSize));
        layout.Offset = new Point(75, 20);
        layout.Scale = 120;
        ExpectLayout(new Point(-1135, 161), layout.GetLocation(game, layout.PanelSize));
        layout.Offset = new Point(int.MaxValue, -1000);
        ExpectLayout(new Point(-820, 100), layout.GetLocation(game, layout.PanelSize));
        layout.Scale = int.MinValue;
        ExpectLayout(new Point(210, 106), new Point(layout.PanelSize.Width, layout.PanelSize.Height));
        ExpectLayout(new Point(10, 20), layout.GetLocation(new Rectangle(10, 20, 100, 100), layout.PanelSize));
    }

    private static void ExpectLayout(Point expected, Point actual)
    {
        if (expected != actual)
        {
            throw new InvalidOperationException("Expected layout " + expected + ", got " + actual + ".");
        }
    }

    private static void CheckTargets()
    {
        ExpectTargets(Modifiers.None, "Любые цели");
        ExpectTargets(Modifiers.Enemies, "Вражеские существа");
        ExpectTargets(Modifiers.Allies, "Союзные существа");
        ExpectTargets(Modifiers.Heroes, "Герои любой команды");
        ExpectTargets(Modifiers.NonHeroes, "Существа, кроме героев");
        ExpectTargets(Modifiers.Enemies | Modifiers.Heroes, "Вражеские герои");
        ExpectTargets(Modifiers.Allies | Modifiers.Heroes, "Союзные герои");
        ExpectTargets(Modifiers.Enemies | Modifiers.NonHeroes, "Вражеские существа, кроме героев");
        ExpectTargets(Modifiers.Allies | Modifiers.NonHeroes, "Союзные существа, кроме героев");

        var teamConflict = Modifiers.Enemies | Modifiers.Allies;
        var typeConflict = Modifiers.Heroes | Modifiers.NonHeroes;
        ExpectTargets(teamConflict, "Конфликт фильтров юнитов");
        ExpectTargets(typeConflict, "Конфликт фильтров юнитов");
        ExpectTargets(teamConflict | Modifiers.Heroes, "Конфликт фильтров юнитов");
        ExpectTargets(teamConflict | Modifiers.NonHeroes, "Конфликт фильтров юнитов");
        ExpectTargets(typeConflict | Modifiers.Enemies, "Конфликт фильтров юнитов");
        ExpectTargets(typeConflict | Modifiers.Allies, "Конфликт фильтров юнитов");
        ExpectTargets(teamConflict | typeConflict, "Конфликт фильтров юнитов");
    }

    private static void ExpectTargets(Modifiers active, string expected)
    {
        string actual = ModifierState.DescribeTargets(active);
        if (actual != expected)
        {
            Console.Error.WriteLine("Unexpected target text for {0}: expected {1}, got {2}.",
                active, expected, actual);
            Environment.Exit(1);
        }
    }

    private static void Expect(Modifiers expected, ModifierState state)
    {
        if (state.Active != expected)
        {
            Console.Error.WriteLine("Expected {0}, got {1}.", expected, state.Active);
            Environment.Exit(1);
        }
    }
}
