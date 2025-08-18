using Microsoft.EntityFrameworkCore;
using CardWebAPI;
using CardWebAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
namespace CardWebAPI.Controllers;

public static class CardEndpoints
{
    //public static void MapCardEndpoints (this IEndpointRouteBuilder routes)
    //{
    //    var group = routes.MapGroup("/api/Card");

    //    group.MapGet("/", async (CardDbContext db) =>
    //    {
    //        return await db.Cards.ToListAsync();
    //    })
    //    .WithName("GetAllCards");

    //    group.MapGet("/{id}", async Task<Results<Ok<Card>, NotFound>> (int cardid, CardDbContext db) =>
    //    {
    //        return await db.Cards.AsNoTracking()
    //            .FirstOrDefaultAsync(model => model.CardId == cardid)
    //            is Card model
    //                ? TypedResults.Ok(model)
    //                : TypedResults.NotFound();
    //    })
    //    .WithName("GetCardById");

    //    group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int cardid, Card card, CardDbContext db) =>
    //    {
    //        var affected = await db.Cards
    //            .Where(model => model.CardId == cardid)
    //            .ExecuteUpdateAsync(setters => setters
    //                .SetProperty(m => m.CardId, card.CardId)
    //                .SetProperty(m => m.CardGuid, card.CardGuid)
    //                .SetProperty(m => m.CardType, card.CardType)
    //                .SetProperty(m => m.IsActive, card.IsActive)
    //                .SetProperty(m => m.EnableAnalytics, card.EnableAnalytics)
    //                );
    //        return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
    //    })
    //    .WithName("UpdateCard");

    //    group.MapPost("/", async (Card card, CardDbContext db) =>
    //    {
    //        db.Cards.Add(card);
    //        await db.SaveChangesAsync();
    //        return TypedResults.Created($"/api/Card/{card.CardId}",card);
    //    })
    //    .WithName("CreateCard");

    //    group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int cardid, CardDbContext db) =>
    //    {
    //        var affected = await db.Cards
    //            .Where(model => model.CardId == cardid)
    //            .ExecuteDeleteAsync();
    //        return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
    //    })
    //    .WithName("DeleteCard");
    //}
}
