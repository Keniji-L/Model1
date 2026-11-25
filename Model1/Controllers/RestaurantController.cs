// นำเข้า Library สำหรับการสร้าง Web API ใน ASP.NET Core
using Microsoft.AspNetCore.Mvc;
// นำเข้า Namespace ของ Models และ DbContext ที่สร้างไว้ในโปรเจกต์
using Model1.Models;

namespace Model1.Controllers
{
    // ระบุว่าคลาสนี้เป็น API Controller (ช่วยจัดการเรื่อง Model Validation และ Binding อัตโนมัติ)
    [ApiController]
    // สร้าง Controller ชื่อ RestaurantController และรับ MapDbContext เข้ามาผ่าน Primary Constructor (Dependency Injection)
    public class RestaurantController(MapDbContext db) : ControllerBase
    {
        // กำหนดให้เมธอดนี้รองรับ HTTP GET Request ตาม URL Path ที่ระบุ
        // หมายเหตุ: ในโค้ดจริงต้องใส่เครื่องหมายคำพูด "..." ครอบ URL ด้วย เช่น [HttpGet("system/api/restaurant/list")]
        [HttpGet("system/api/restaurant/list")]
        public ApiResult list(
            int pageNum = 1,               // เลขหน้าปัจจุบัน (ค่าเริ่มต้นคือหน้า 1)
            int pageSize = 10,             // จำนวนรายการต่อหน้า (ค่าเริ่มต้นคือ 10 รายการ)
            string? restaurantName = null, // พารามิเตอร์สำหรับค้นหาชื่อร้านอาหาร (ส่งหรือไม่ส่งก็ได้)
            string? restaurantType = null) // พารามิเตอร์สำหรับกรองประเภทร้านอาหาร (ส่งหรือไม่ส่งก็ได้)
        {
            // สร้าง Queryable จากตาราง Restaurants เพื่อเตรียมต่อเงื่อนไขการค้นหา (ยังไม่ดึงข้อมูลจากฐานข้อมูลจริง)
            var q = db.Restaurants.AsQueryable();

            // ตรวจสอบว่ามีการส่งค่า restaurantName มาหรือไม่ (ไม่เป็น null และไม่เป็นค่าว่าง)
            if (!string.IsNullOrEmpty(restaurantName))
                // กรองข้อมูลเฉพาะร้านที่มีชื่อตรงกับคำค้นหาบางส่วน (เทียบเท่า SQL LIKE '%restaurantName%')
                q = q.Where(x => x.RestaurantName!.Contains(restaurantName));

            // ตรวจสอบว่ามีการส่งค่า restaurantType มาหรือไม่
            if (!string.IsNullOrEmpty(restaurantType))
                // กรองข้อมูลเฉพาะร้านที่มีประเภทตรงกับที่ระบุแบบเป๊ะๆ (เทียบเท่า SQL WHERE RestaurantType = '...')
                q = q.Where(x => x.RestaurantType == restaurantType);

            int total = q.Count();
            var rows = q.OrderBy(x => x.RestaurantId).Skip((pageNum - 1) * pageSize).Take(pageSize).ToList().Select(x => new { x.RestaurantId, x.RestaurantName, x.Address, x.Phone, rating = x.Rating.ToString(), x.PriceRange, x.RestaurantType, x.ImageUrl, x.Description, distance = x.Distance.ToString(), businessType = "Restaurant" }); 

            // ส่งผลลัพธ์กลับไปในรูปแบบมาตรฐานของระบบ (ApiResult)
            // หมายเหตุ: ในโค้ดนี้ยังไม่ได้นำตัวแปร q มาทำ Pagination (Skip/Take) และยังไม่ได้ส่งข้อมูลกลับไปใน Ok(...)
            return ApiResult.Ok(new {total,rows});
        }
    }
}
