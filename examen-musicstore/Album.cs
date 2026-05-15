using System;
using System.Collections.Generic;
using System.Text;

namespace examen_musicstore
{
    internal class Album
    {
        private string titulo;
        private string artista;
        private int anyo;
        private bool disponible;


        public Album(string titulo, string artista, int anyo, bool disponible)
        {
            this.titulo = titulo;
            this.artista = artista;
            this.anyo = anyo;
            this.disponible = disponible;
        }

        public string getTitulo()
        {
            return titulo;
        }

        public string getArtista()
        {
            return artista;
        }

        public int getAnyo()
        {

            return anyo;
        }

        public bool isDisponible()
        {
            return disponible;
        }

        public override string ToString()
        {
            return "Titulo: " + titulo + "-" + "Artista: " + artista + "(" + anyo + ")";
        }
    }
}
