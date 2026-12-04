public static class Probe {
    public static void Run() {
    Console.WriteLine(">>> Проба <<<");
    Guild firstGuild = new Guild("Первая гильдия");
    Guild emptyGuild = new Guild("Пустая гильдия");
    Hero probeHero = new Hero("Учебный герой", 100);
    firstGuild.Heroes.Add(probeHero);

    Console.WriteLine($"Участников в пустой гильдии: {emptyGuild.Heroes.Count}");

    foreach (Hero hero in emptyGuild.Heroes) {
        Console.WriteLine($"{hero.Name}");
    }

    emptyGuild.Heroes.Add(probeHero);
    Console.WriteLine($"Участников в пустой гильдии после добавления: {emptyGuild.Heroes.Count}");
}
}