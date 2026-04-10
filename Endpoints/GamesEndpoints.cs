using firstAppAsp.Data;
using firstAppAsp.Dtos;
using firstAppAsp.Models;

using Microsoft.EntityFrameworkCore;

namespace firstAppAsp.Endpoints;

public static class GamesEndpoints
{
    const string GetGameByIdRouteName = "GetGameById";


    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");
        //GET /games
        group.MapGet("/", async (GameStoreContex dbContext)
            => await dbContext.Games
                    .Include(game => game.Genre)
                    .Select(game => new GameSummaryDto(
                        game.Id,
                        game.Name,
                        game.Genre!.Name,
                        game.Price,
                        game.ReleaseDate
                    ))
                        .AsNoTracking()
                        .ToListAsync());

        //GET /games/{id}
        group.MapGet("/{id}", async (int id, GameStoreContex dbContext) =>
        {
            var game = await dbContext.Games.FindAsync(id);

            return game is null ? Results.NotFound() : Results.Ok(
                new GameDetailsDto(
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.ReleaseDate
                )
            );
        })
            .WithName(GetGameByIdRouteName);

        //POST /games
        group.MapPost("/", async (CreateGameDto newGame, GameStoreContex dbContext) =>
        {
            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };

            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();

            GameDetailsDto gameDto = new(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameByIdRouteName, new { id = gameDto.Id }, gameDto);
        });

        //PUT /games/{id}
        group.MapPut("/{id}", async(int id, UpdateGameDto updatedGame, GameStoreContex dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            existingGame.Name = updatedGame.Name;
            existingGame.GenreId = updatedGame.GenreId;
            existingGame.Price = updatedGame.Price;
            existingGame.ReleaseDate = updatedGame.ReleaseDate;
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        //DELETE /GAMES/{id}
        group.MapDelete("/{id}", async (int id, GameStoreContex dbContext) =>
        {
            var game = await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();
            
            return Results.NoContent();
        });

    }
}