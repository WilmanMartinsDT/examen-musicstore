using examen_musicstore;
static void main (String[] args) {

    List<Album> albums = new List<Album>();

    Album album1 = new Album("The Dark Side of the Moon", "Pink Floyd", 1973, true);
    Album album2 = new Album("Abbey Road", "The Beatles", 1969, true);
    Album album3 = new Album("Thriller", "Michael Jackson", 1982, false);

    foreach (Album album in albums)
    {
        Console.WriteLine(album.ToString());
    }

    foreach (Album album in albums)
    {
        if (album.getArtista().Contains("Michael Jackson"))
        {
            Console.WriteLine(album.ToString());
        }
    }

    Console.WriteLine(DateTime.Now.ToShortDateString());

    GuardarAlbums(albums, @"C:\Users\Wilman Martins\Desktop\albums.txt");
}

static void GuardarAlbums(List<Album> albums, string ruta)
{
    StreamWriter writer = File.CreateText(ruta);

    foreach(Album album in albums)
    {
        Console.WriteLine(album.getTitulo()+";"+album.getArtista()+";"+album.getAnyo()+";"+album.isDisponible());
    }
    writer.Close();
}