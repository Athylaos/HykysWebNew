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
            Framework = "Blazor, .NET 10",
            Repository = "Athylaos/Pinula",
            StartedOn = new(2025, 11, 25),
            Description =
            [
                "Aplikace pro vytváření, sdílení a hledání receptů. Hlídá suroviny v lednici, sama sestaví nákupní seznam a pomáhá s plánováním vaření pro celou rodinu.",
                "Frontend je Blazor WebAssembly, backend ASP.NET Core API nad databází PostgreSQL. Celé to běží na mém serveru."
            ],
            Features =
            [
                "Společná domácnost – celá rodina sdílí spíž, jídelníček i nákupy, každý má vlastní účet",
                "Recepty – vytváření, sdílení a vyhledávání",
                "Správa surovin v lednici",
                "Automatické nákupní seznamy",
                "Plánování vaření"
            ],
            Stack =
            [
                new("Backend",
                [
                    new("ASP.NET Core Minimal API", "přijímá požadavky z aplikace"),
                    new("C# a .NET 10", "stejný jazyk na serveru i v prohlížeči"),
                    new("Mapster", "převádí data mezi vrstvami")
                ]),
                new("UI",
                [
                    new("Blazor WebAssembly", "aplikace běží přímo v prohlížeči"),
                    new("Bootstrap 5", "rozložení a základní prvky")
                ]),
                new("Data",
                [
                    new("PostgreSQL 16", "hlavní databáze"),
                    new("Entity Framework Core", "práce s databází z C#"),
                    new("Open Food Facts", "údaje o potravinách")
                ]),
                new("Zabezpečení",
                [
                    new("JWT", "přihlášení uživatelů"),
                    new("BCrypt", "hesla jsou uložená jen jako otisk"),
                    new("Rate limiting", "brzdí příliš mnoho požadavků"),
                    new("Resend", "ověřovací e-maily")
                ]),
                new("Lokalizace",
                [
                    new(".resx", "texty aplikace v češtině a angličtině"),
                    new("jsonb", "názvy surovin a receptů ve více jazycích"),
                    new("DeepL", "překlad obsahu")
                ]),
                new("Obrázky",
                [
                    new("SkiaSharp", "zpracování nahraných fotek"),
                    new("WebP", "menší soubory, rychlejší načítání")
                ]),
                new("Testy",
                [
                    new("xUnit", "testy logiky na serveru"),
                    new("Moq a FluentAssertions", "náhradní služby a čitelné kontroly"),
                    new("SQLite", "databáze v paměti jen pro testy"),
                    new("GitHub Actions", "spustí testy po každé změně")
                ]),
                new("Provoz",
                [
                    new("Docker Compose", "databáze, API a web v kontejnerech"),
                    new("Proxmox", "můj domácí server"),
                    new("Nginx", "posílá aplikaci do prohlížeče"),
                    new("Cloudflare Tunnel", "bezpečná cesta z internetu")
                ])
            ],
            Links =
            [
                new("pinula.app", "https://pinula.app", LinkKind.Live),
                new("GitHub", "https://github.com/Athylaos/Pinula", LinkKind.Source)
            ]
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
            Framework = "Blazor Server",
            StartedOn = new(2026, 12, 11),
            Description =
            [
                "Web, na kterém ukazuju svoje projekty. Stránka Status přes API kontroluje, jestli běží služby na mém serveru.",
                "Tohle je druhá verze, napsaná od nuly v Blazor Serveru na .NET 10 – bez Bootstrapu a bez JavaScriptového frameworku."
            ],
            Parts =
            [
                new("Katalog", "Všechny projekty jsou popsané na jednom místě. Seznam i detaily se z něj skládají samy.", "C#"),
                new("Server", "Z katalogu poskládá hotovou stránku.", "Blazor Server, .NET 10"),
                new("Prohlížeč", "Dostane hotovou stránku a jen kousek JavaScriptu na mobilní menu.", "HTML, CSS")
            ],
            Features =
            [
                "Projekty generované z jednoho katalogu",
                "Stav služeb na domácím serveru",
                "Vlastní design systém v čistém CSS"
            ],
            Stack =
            [
                new("Backend",
                [
                    new("Blazor Server", "skládá stránky na serveru"),
                    new("C# a .NET 10", "celý web v jednom jazyce")
                ]),
                new("UI",
                [
                    new("HTML a CSS", "vlastní vzhled bez Bootstrapu"),
                    new("Geist a Geist Mono", "písmo uložené přímo na webu"),
                    new("JavaScript", "jen pro menu na mobilu")
                ]),
                new("Data",
                [
                    new("Katalog v C#", "popis všech projektů na jednom místě"),
                    new("GitHub API", "aktuální počet commitů")
                ]),
                new("Vývoj",
                [
                    new("Git a GitHub", "historie změn"),
                    new("Rider", "vývojové prostředí")
                ])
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
            Framework = ".NET MAUI",
            StartedOn = new(2025, 9, 1),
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
            Parts =
            [
                new("Obrazovky", "Seznam knih, detail, přidání, úprava, autoři a oblíbené.", ".NET MAUI, XAML"),
                new("Logika", "Každá obrazovka má vlastní logiku oddělenou od vzhledu.", "C#, MVVM"),
                new("Úložiště", "Všechny knihy leží v jednom souboru přímo v telefonu.", "JSON")
            ],
            Features =
            [
                "Přidávání a úprava knih",
                "Vyhledávání a filtrování",
                "Fotky z fotoaparátu nebo galerie",
                "Lokální ukládání"
            ],
            Stack =
            [
                new("UI",
                [
                    new(".NET MAUI", "mobilní aplikace v C#"),
                    new("XAML", "popis obrazovek")
                ]),
                new("Logika",
                [
                    new("C# a .NET 9", "všechen kód aplikace"),
                    new("MVVM Toolkit", "odděluje logiku od vzhledu")
                ]),
                new("Data",
                [
                    new("JSON", "všechny knihy v jednom souboru"),
                    new("MediaPicker", "fotky z fotoaparátu a galerie")
                ])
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
            Framework = "Unity",
            StartedOn = new(2025, 4, 1),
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
            Parts =
            [
                new("Šablony", "Suroviny, předměty a úrovně jsou popsané daty, takže se dají snadno přidávat.", "ScriptableObject"),
                new("Hra", "Stanice, výzkum a výroba si šablony načítají samy.", "Unity, C#"),
                new("Postup", "Uloží se do souboru, který jde přenést na jiné zařízení.", "JSON")
            ],
            Features =
            [
                "Odemykání podlaží a surovin",
                "Animované stanice a jejich vylepšování",
                "Výroba a výzkum předmětů",
                "Export a import postupu"
            ],
            Stack =
            [
                new("Hra",
                [
                    new("Unity 2022", "herní engine"),
                    new("C#", "veškerá herní logika"),
                    new("Input System", "ovládání")
                ]),
                new("Data",
                [
                    new("ScriptableObject", "šablony podlaží, předmětů a výzkumu"),
                    new("JSON", "uložený postup hráče")
                ]),
                new("Grafika",
                [
                    new("Aseprite", "pixel art a animace budov"),
                    new("TextMesh Pro", "texty ve hře")
                ]),
                new("Vydání",
                [
                    new("Inno Setup", "instalátor pro Windows")
                ])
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
            Framework = "Unity",
            StartedOn = new(2025, 2, 1),
            Duration = "1 měsíc",
            Version = "2.2",
            YouTubeId = "6hPNteFSQVo",
            Description =
            [
                "Můj první skutečný projekt v Unity. Chtěl jsem udělat hru inspirovanou Space Invaders, ale ve 3D. Na ní jsem se naučil základy enginu.",
                "Nepřátelé předvídají pohyb hráče – tak přesně, že jsem jim musel přidat nepřesnost, aby se hra dala hrát. Hráč sbírá power-upy, které dočasně vylepší loď, a za získané body si ji v menu trvale vylepšuje.",
                "3D modely jsou z Blenderu, 2D grafika z Inkscape a Aseprite."
            ],
            Parts =
            [
                new("Grafika", "3D modely a 2D grafika pro hru.", "Blender, Inkscape, Aseprite"),
                new("Svět", "Asteroidy se generují samy, takže je každá hra jiná.", "Unity, C#"),
                new("Nepřátelé", "Odhadují, kam poletíš, a střílejí před tebe.", "C#")
            ],
            Features =
            [
                "Procedurálně generované asteroidy",
                "Nepřátelé, kteří míří s předstihem",
                "Power-upy",
                "Vylepšování lodi"
            ],
            Stack =
            [
                new("Hra",
                [
                    new("Unity 2022", "herní engine"),
                    new("C#", "pohyb lodi, nepřátelé a asteroidy"),
                    new("Input System", "ovládání")
                ]),
                new("Data",
                [
                    new("PlayerPrefs", "mince, vylepšení a nejlepší skóre")
                ]),
                new("Grafika",
                [
                    new("Blender", "3D modely"),
                    new("Inkscape", "2D grafika"),
                    new("Aseprite", "2D grafika v pixel artu"),
                    new("TextMesh Pro", "texty ve hře")
                ]),
                new("Vydání",
                [
                    new("Inno Setup", "instalátor pro Windows")
                ])
            ],
            WebGame = new("files/games/shoot-ship-squadron/v20", "26 MB",
            [
                new(["W", "S"], "nahoru a dolů"),
                new(["A", "D"], "náklon do stran"),
                new(["Shift"], "zrychlení"),
                new(["Mezerník"], "střelba")
            ]),
            Links =
            [
                new("Hrát online", "projects/ShootShipSquadron/play", LinkKind.Play),
                new("Stáhnout pro Windows", "files/SSS_Installer.exe", LinkKind.Download)
            ],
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

    /// <summary>Project after the given one, wraps around at the end.</summary>
    public static Project Next(Project project) =>
        All[(All.ToList().IndexOf(project) + 1) % All.Count];
}
