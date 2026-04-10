using firstAppAsp.Data;
using firstAppAsp.Dtos;

using Microsoft.EntityFrameworkCore;

namespace firstAppAsp.Endpoints;

public static class GenresEndpoints
{
    public static void MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");
        //GET /genres
        group.MapGet("/", async (GameStoreContex dbContext)
            => await dbContext.Genres
                    .Select(genre => new GenreDto(
                        genre.Id,
                        genre.Name
                    ))
                        .AsNoTracking()
                        .ToListAsync());
    }
}