namespace HykysWeb.Data;

public static class ProjectCatalog
{
    private const string Img = "img/projects";

    public static IReadOnlyList<Project> All { get; } =
    [
        new()
        {
            Slug = "Pinula",
            Name = "Pinula",
            Tagline = "Rodinná správa vaření a nákupů",
            Platform = "Web",
            Status = ProjectStatus.InDevelopment,
            Logo = $"{Img}/pinula/logo.webp",
            Tech = ["C#", "Blazor WebAssembly", "ASP.NET Core Minimal API", "PostgreSQL"],
            Description =
            [
                "Aplikace pro vytváření, sdílení a hledání receptů. Hlídá suroviny v lednici, sama sestaví nákupní seznam a pomáhá s plánováním vaření pro celou rodinu.",
                "Frontend je Blazor WebAssembly, backend ASP.NET Core API nad databází PostgreSQL. Celé to běží na mém serveru."
            ],
            Features =
            [
                "Recepty – vytváření, sdílení a vyhledávání",
                "Správa surovin v lednici",
                "Automatické nákupní seznamy",
                "Plánování vaření"
            ],
            Links = [new("GitHub", "https://github.com/Athylaos/Pinula", LinkKind.Source)]
        },
        new()
        {
            Slug = "HykysWeb",
            Name = "Tenhle web",
            Tagline = "Druhá verze mého osobního webu se statusem serveru",
            Platform = "Web",
            Status = ProjectStatus.InDevelopment,
            Logo = $"{Img}/hykysweb/logo.webp",
            Thumbnail = $"{Img}/hykysweb/home.webp",
            Tech = ["C#", "Blazor Server", "ASP.NET Core", ".NET 10"],
            Started = "12/2026",
            Description =
            [
                "Web, na kterém ukazuju svoje projekty. Stránka Status přes API kontroluje, jestli běží služby na mém serveru.",
                "Tohle je druhá verze, napsaná od nuly v Blazor Serveru na .NET 10 – bez Bootstrapu a bez JavaScriptového frameworku."
            ],
            Features =
            [
                "Projekty generované z jednoho katalogu",
                "Stav služeb na domácím serveru",
                "Vlastní design systém v čistém CSS"
            ]
        },
        new()
        {
            Slug = "BookLib",
            Name = "BookLib",
            Tagline = "Organizér domácí knihovny pro Android",
            Platform = "Android",
            Status = ProjectStatus.Finished,
            Logo = $"{Img}/booklib/logo.webp",
            Tech = ["C#", ".NET MAUI"],
            Started = "9/2025",
            Duration = "2 týdny",
            Version = "2.4",
            YouTubeId = "gZcZAldOHbk",
            PortraitGallery = true,
            Description =
            [
                "Aplikaci jsem udělal pro sebe, protože jsem nenašel žádnou, která by splňovala moje požadavky. Chtěl jsem jednoduše zaznamenat všechny knihy, které mám – jejich stav, základní informace, kde jsou uložené a jejich fotku.",
                "Knihy jde přidávat a upravovat, fotku vyfotit přímo v aplikaci nebo vybrat z galerie. Seznam se dá filtrovat podle autora a názvu, knihy jde označit jako oblíbené a zobrazit jejich detail.",
                "Aplikace je postavená v .NET MAUI a knihy ukládá do JSON souboru v zařízení."
            ],
            Features =
            [
                "Přidávání a úprava knih",
                "Vyhledávání a filtrování",
                "Fotky z fotoaparátu nebo galerie",
                "Lokální ukládání"
            ],
            Links =
            [
                new("Stáhnout .apk", "files/BookLib.apk", LinkKind.Download),
                new("GitHub", "https://github.com/Athylaos/BookLib", LinkKind.Source)
            ],
            Gallery =
            [
                new($"{Img}/booklib/library.webp", "Seznam knih v knihovně"),
                new($"{Img}/booklib/detail.webp", "Detail knihy"),
                new($"{Img}/booklib/add.webp", "Přidání nové knihy"),
                new($"{Img}/booklib/authors.webp", "Filtrování podle autorů")
            ]
        },
        new()
        {
            Slug = "RobosJwlry",
            Name = "Robo's Jwlry",
            Tagline = "Idle mining hra v pixel artu",
            Platform = "Windows",
            Status = ProjectStatus.Finished,
            Logo = $"{Img}/robos-jwlry/logo.webp",
            Cover = $"{Img}/robos-jwlry/hero.webp",
            Thumbnail = $"{Img}/robos-jwlry/ingame.webp",
            Tech = ["Unity", "C#", "Aseprite"],
            Started = "4/2025",
            Duration = "3–4 měsíce",
            Version = "2.4",
            YouTubeId = "J9xuB3MAodk",
            Description =
            [
                "Chtěl jsem udělat hru, která se dá hrát na pozadí, podobně jako Cookie Clicker. Pixel art jsem zvolil, aby hra měla vlastní osobnost. Hlavním cílem bylo naučit se pracovat s větším množstvím dat a herních komponent.",
                "Cílem hry je odemknout všechna podlaží a všechny předměty. Hráč vyrábí elektřinu, těží suroviny, vyrábí z nich složitější předměty a prodává je za mince. Staví a vylepšuje těžební, výzkumné a šperkařské stanice, generátory a slévárny a za výzkumné body a mince odemyká nové předměty.",
                "Hru jsem psal tak, aby šla snadno rozšiřovat o další úrovně, suroviny, předměty nebo questy. Skoro všechno je definované přes ScriptableObject šablony a kód k nim přistupuje dynamicky.",
                "Postup se ukládá do JSON souboru. V nastavení ho jde exportovat, načíst na jiném zařízení nebo resetovat."
            ],
            Features =
            [
                "Odemykání podlaží a surovin",
                "Animované stanice a jejich vylepšování",
                "Výroba a výzkum předmětů",
                "Export a import postupu"
            ],
            Links = [new("Stáhnout pro Windows", "files/RJ_Installer.exe", LinkKind.Download)],
            Gallery =
            [
                new($"{Img}/robos-jwlry/ingame.webp", "Hlavní obrazovka se stanicemi"),
                new($"{Img}/robos-jwlry/research.webp", "Strom výzkumu"),
                new($"{Img}/robos-jwlry/smelting.webp", "Slévárna")
            ]
        },
        new()
        {
            Slug = "ShootShipSquadron",
            Name = "Shoot Ship Squadron",
            Tagline = "3D vesmírná roguelike střílečka",
            Platform = "Windows",
            Status = ProjectStatus.Finished,
            Logo = $"{Img}/shoot-ship-squadron/logo.webp",
            Cover = $"{Img}/shoot-ship-squadron/hero.webp",
            Thumbnail = $"{Img}/shoot-ship-squadron/hero.webp",
            Tech = ["Unity", "C#", "Blender", "Aseprite", "Inkscape"],
            Started = "2/2025",
            Duration = "1 měsíc",
            Version = "2.2",
            YouTubeId = "6hPNteFSQVo",
            Description =
            [
                "Můj první skutečný projekt v Unity. Chtěl jsem udělat hru inspirovanou Space Invaders, ale ve 3D. Na ní jsem se naučil základy enginu.",
                "Nepřátelé předvídají pohyb hráče – tak přesně, že jsem jim musel přidat nepřesnost, aby se hra dala hrát. Hráč sbírá power-upy, které dočasně vylepší loď, a za získané body si ji v menu trvale vylepšuje.",
                "3D modely jsou z Blenderu, 2D grafika z Inkscape a Aseprite."
            ],
            Features =
            [
                "Procedurálně generované asteroidy",
                "Nepřátelé, kteří míří s předstihem",
                "Power-upy",
                "Vylepšování lodi"
            ],
            Links = [new("Stáhnout pro Windows", "files/SSS_Installer.exe", LinkKind.Download)],
            Gallery =
            [
                new($"{Img}/shoot-ship-squadron/ingame.webp", "Souboj mezi asteroidy"),
                new($"{Img}/shoot-ship-squadron/menu.webp", "Hlavní menu"),
                new($"{Img}/shoot-ship-squadron/upgrades.webp", "Vylepšování lodi")
            ]
        }
    ];

    public static Project? Find(string slug) =>
        All.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
}
