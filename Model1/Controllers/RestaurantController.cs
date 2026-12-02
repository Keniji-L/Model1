using Microsoft.AspNetCore.Mvc;
using Model1.Models;

[ApiController]
public class RestarantController(MapDbContext db) : ControllerBase
{
    [HttpGet("system/api/restaurant/list")]
    public ApiResult List(int pageNum = 1, int pageSize = 10, string? restaurantName = null, string? restaurantType = null)
    {
        var q = db.Restaurants.AsQueryable();

        if (!string.IsNullOrEmpty(restaurantName))
            q = q.Where(z => z.RestaurantName != null && restaurantName.Contains(restaurantName));
        if (!string.IsNullOrEmpty(restaurantType))
            q = q.Where(z => z.RestaurantType == restaurantType);

        var total = q.Count();
        var rows = q.OrderBy(x=>x.RestaurantId).Skip((pageNum - 1) * pageSize).Take(pageSize).ToList().Select(x =>
            new
            {
                x.RestaurantId,
                x.RestaurantName,
                x.Address,
                x.Phone,
                rating = x.Rating.ToString(),
                x.PriceRange,
                x.RestaurantType,
                x.ImageUrl,
                x.Description,
                distance = x.Distance.ToString(),
                businessType = "restaurant"
            }
);

        return ApiResult.Ok(new { total, rows });
    }
    [HttpGet("system/api/restaurant/{restaurantid}")]
    public ApiResult Detail(int restaurantId)
    {
        var r = db.Restaurants.FirstOrDefault(x => x.RestaurantId == restaurantId);
        if (r == null)
            return ApiResult.Fail(404, "Restaurant not found");

        return ApiResult.Ok(new
        {
            r.BusinessHours,
            r.RemainingParkingSpaces,
            r.RestaurantId,
            r.RestaurantName,
            r.Address,
            r.Phone,
            r.Rating,
            r.PriceRange,
            r.RestaurantType,
            r.ImageUrl,
            r.Description,
            r.Distance,
            businessType = "restaurant"


        });

    }

}

