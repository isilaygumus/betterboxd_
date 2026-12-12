namespace betterboxd_web.Services;

// Oscar "En İyi Film" adayları. Veritabanında Oscar bilgisi olmadığı için burada tutuluyor.
// Film adları veritabanında Türkçe olduğundan eşleştirme yönetmen + yıl ile yapılır.
// Yıl: filmin yılı (tören bir sonraki yıl yapılır). Yeni yıl eklemek için listeye satır eklemek yeterli.
public static class OscarData
{
    public record Nominee(int Year, string Director, string Title, bool Winner = false);

    // Filmin yılından tören numarası: 2023 filmleri -> 96. Oscar
    public static int CeremonyNumber(int filmYear) => filmYear - 1927;

    public static readonly List<Nominee> BestPicture = new()
    {
        // 45. Oscar
        new(1972, "Francis Ford Coppola", "The Godfather", true),
        new(1972, "Bob Fosse", "Cabaret"),
        new(1972, "John Boorman", "Deliverance"),
        new(1972, "Jan Troell", "The Emigrants"),
        new(1972, "Martin Ritt", "Sounder"),

        // 67. Oscar
        new(1994, "Robert Zemeckis", "Forrest Gump", true),
        new(1994, "Mike Newell", "Four Weddings and a Funeral"),
        new(1994, "Quentin Tarantino", "Pulp Fiction"),
        new(1994, "Robert Redford", "Quiz Show"),
        new(1994, "Frank Darabont", "The Shawshank Redemption"),

        // 87. Oscar
        new(2014, "Alejandro González Iñárritu", "Birdman", true),
        new(2014, "Clint Eastwood", "American Sniper"),
        new(2014, "Richard Linklater", "Boyhood"),
        new(2014, "Wes Anderson", "The Grand Budapest Hotel"),
        new(2014, "Morten Tyldum", "The Imitation Game"),
        new(2014, "Ava DuVernay", "Selma"),
        new(2014, "James Marsh", "The Theory of Everything"),
        new(2014, "Damien Chazelle", "Whiplash"),

        // 88. Oscar
        new(2015, "Tom McCarthy", "Spotlight", true),
        new(2015, "Adam McKay", "The Big Short"),
        new(2015, "Steven Spielberg", "Bridge of Spies"),
        new(2015, "John Crowley", "Brooklyn"),
        new(2015, "George Miller", "Mad Max: Fury Road"),
        new(2015, "Ridley Scott", "The Martian"),
        new(2015, "Alejandro González Iñárritu", "The Revenant"),
        new(2015, "Lenny Abrahamson", "Room"),

        // 89. Oscar
        new(2016, "Barry Jenkins", "Moonlight", true),
        new(2016, "Denis Villeneuve", "Arrival"),
        new(2016, "Denzel Washington", "Fences"),
        new(2016, "Mel Gibson", "Hacksaw Ridge"),
        new(2016, "David Mackenzie", "Hell or High Water"),
        new(2016, "Theodore Melfi", "Hidden Figures"),
        new(2016, "Damien Chazelle", "La La Land"),
        new(2016, "Garth Davis", "Lion"),
        new(2016, "Kenneth Lonergan", "Manchester by the Sea"),

        // 90. Oscar
        new(2017, "Guillermo del Toro", "The Shape of Water", true),
        new(2017, "Luca Guadagnino", "Call Me by Your Name"),
        new(2017, "Joe Wright", "Darkest Hour"),
        new(2017, "Christopher Nolan", "Dunkirk"),
        new(2017, "Jordan Peele", "Get Out"),
        new(2017, "Greta Gerwig", "Lady Bird"),
        new(2017, "Paul Thomas Anderson", "Phantom Thread"),
        new(2017, "Steven Spielberg", "The Post"),
        new(2017, "Martin McDonagh", "Three Billboards Outside Ebbing, Missouri"),

        // 91. Oscar
        new(2018, "Peter Farrelly", "Green Book", true),
        new(2018, "Ryan Coogler", "Black Panther"),
        new(2018, "Spike Lee", "BlacKkKlansman"),
        new(2018, "Bryan Singer", "Bohemian Rhapsody"),
        new(2018, "Yorgos Lanthimos", "The Favourite"),
        new(2018, "Alfonso Cuarón", "Roma"),
        new(2018, "Bradley Cooper", "A Star Is Born"),
        new(2018, "Adam McKay", "Vice"),

        // 92. Oscar
        new(2019, "Bong Joon-ho", "Parasite", true),
        new(2019, "James Mangold", "Ford v Ferrari"),
        new(2019, "Martin Scorsese", "The Irishman"),
        new(2019, "Taika Waititi", "Jojo Rabbit"),
        new(2019, "Todd Phillips", "Joker"),
        new(2019, "Greta Gerwig", "Little Women"),
        new(2019, "Noah Baumbach", "Marriage Story"),
        new(2019, "Sam Mendes", "1917"),
        new(2019, "Quentin Tarantino", "Once Upon a Time in Hollywood"),

        // 93. Oscar
        new(2020, "Chloé Zhao", "Nomadland", true),
        new(2020, "Florian Zeller", "The Father"),
        new(2020, "Shaka King", "Judas and the Black Messiah"),
        new(2020, "David Fincher", "Mank"),
        new(2020, "Lee Isaac Chung", "Minari"),
        new(2020, "Emerald Fennell", "Promising Young Woman"),
        new(2020, "Darius Marder", "Sound of Metal"),
        new(2020, "Aaron Sorkin", "The Trial of the Chicago 7"),

        // 94. Oscar
        new(2021, "Sian Heder", "CODA", true),
        new(2021, "Kenneth Branagh", "Belfast"),
        new(2021, "Adam McKay", "Don't Look Up"),
        new(2021, "Ryusuke Hamaguchi", "Drive My Car"),
        new(2021, "Denis Villeneuve", "Dune"),
        new(2021, "Reinaldo Marcus Green", "King Richard"),
        new(2021, "Paul Thomas Anderson", "Licorice Pizza"),
        new(2021, "Guillermo del Toro", "Nightmare Alley"),
        new(2021, "Jane Campion", "The Power of the Dog"),
        new(2021, "Steven Spielberg", "West Side Story"),

        // 95. Oscar
        new(2022, "Daniel Kwan, Daniel Scheinert", "Everything Everywhere All at Once", true),
        new(2022, "Edward Berger", "All Quiet on the Western Front"),
        new(2022, "James Cameron", "Avatar: The Way of Water"),
        new(2022, "Martin McDonagh", "The Banshees of Inisherin"),
        new(2022, "Baz Luhrmann", "Elvis"),
        new(2022, "Steven Spielberg", "The Fabelmans"),
        new(2022, "Todd Field", "Tár"),
        new(2022, "Joseph Kosinski", "Top Gun: Maverick"),
        new(2022, "Ruben Östlund", "Triangle of Sadness"),
        new(2022, "Sarah Polley", "Women Talking"),

        // 96. Oscar
        new(2023, "Christopher Nolan", "Oppenheimer", true),
        new(2023, "Cord Jefferson", "American Fiction"),
        new(2023, "Justine Triet", "Anatomy of a Fall"),
        new(2023, "Greta Gerwig", "Barbie"),
        new(2023, "Alexander Payne", "The Holdovers"),
        new(2023, "Martin Scorsese", "Killers of the Flower Moon"),
        new(2023, "Bradley Cooper", "Maestro"),
        new(2023, "Celine Song", "Past Lives"),
        new(2023, "Yorgos Lanthimos", "Poor Things"),
        new(2023, "Jonathan Glazer", "The Zone of Interest"),

        // 97. Oscar
        new(2024, "Sean Baker", "Anora", true),
        new(2024, "Brady Corbet", "The Brutalist"),
        new(2024, "James Mangold", "A Complete Unknown"),
        new(2024, "Edward Berger", "Conclave"),
        new(2024, "Denis Villeneuve", "Dune: Part Two"),
        new(2024, "Jacques Audiard", "Emilia Pérez"),
        new(2024, "Walter Salles", "I'm Still Here"),
        new(2024, "RaMell Ross", "Nickel Boys"),
        new(2024, "Coralie Fargeat", "The Substance"),
        new(2024, "Jon M. Chu", "Wicked"),
    };

    // Veritabanındaki film bu yılın adayı mı? Yönetmen adı büyük/küçük harf duyarsız karşılaştırılır.
    public static Nominee? Find(string director, int year) =>
        BestPicture.FirstOrDefault(n =>
            n.Year == year && string.Equals(n.Director, director.Trim(), StringComparison.OrdinalIgnoreCase));
}
