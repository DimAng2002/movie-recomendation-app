using BlazorApp1.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlazorApp1.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
 private List<MovieDataRepresentation> GetMovies()
    {
        return new List<MovieDataRepresentation>
        {
            new() { Title = "Star Wars: A New Hope", Year = "1977", Genre = "Action, Sci-Fi", imdbID = "tt0076759", imdbRating = "8.6" },
            new() { Title = "The Empire Strikes Back", Year = "1980", Genre = "Action, Sci-Fi", imdbID = "tt0080684", imdbRating = "8.7" },
            new() { Title = "Return of the Jedi", Year = "1983", Genre = "Action, Sci-Fi", imdbID = "tt0086190", imdbRating = "8.3" },

            new() { Title = "The Dark Knight", Year = "2008", Genre = "Action, Crime", imdbID = "tt0468569", imdbRating = "9.0" },
            new() { Title = "Batman Begins", Year = "2005", Genre = "Action, Crime", imdbID = "tt0372784", imdbRating = "8.2" },

            new() { Title = "Inception", Year = "2010", Genre = "Sci-Fi, Thriller", imdbID = "tt1375666", imdbRating = "8.8" },
            new() { Title = "Interstellar", Year = "2014", Genre = "Sci-Fi, Drama", imdbID = "tt0816692", imdbRating = "8.7" },

            new() { Title = "Titanic", Year = "1997", Genre = "Drama, Romance", imdbID = "tt0120338", imdbRating = "7.9" },
            new() { Title = "The Notebook", Year = "2004", Genre = "Drama, Romance", imdbID = "tt0332280", imdbRating = "7.8" },

            new() { Title = "The Hangover", Year = "2009", Genre = "Comedy", imdbID = "tt1119646", imdbRating = "7.7" },
            new() { Title = "Superbad", Year = "2007", Genre = "Comedy", imdbID = "tt0829482", imdbRating = "7.6" },

            new() { Title = "Avengers: Endgame", Year = "2019", Genre = "Action, Sci-Fi", imdbID = "tt4154796", imdbRating = "8.4" },
            new() { Title = "Iron Man", Year = "2008", Genre = "Action, Sci-Fi", imdbID = "tt0371746", imdbRating = "7.9" },

            new() { Title = "Parasite", Year = "2019", Genre = "Drama, Thriller", imdbID = "tt6751668", imdbRating = "8.5" },
            new() { Title = "Joker", Year = "2019", Genre = "Drama, Crime", imdbID = "tt7286456", imdbRating = "8.4" }
        };
    }
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string title)
    {
        if (title == null)
        {
            return BadRequest("Cannot search for null title");
        }
        var movies = GetMovies();
        var moviesFound = movies.Where(m => m.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        if (moviesFound == null)
        {
            return NotFound("No Movie with such title");
        }

        return Ok(moviesFound);
    }
}