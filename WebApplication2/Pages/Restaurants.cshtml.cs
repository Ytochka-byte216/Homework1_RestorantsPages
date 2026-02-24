using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication2.Pages
{
    public class RestaurantsModel : PageModel
    {
        // Класс, описывающий ресторан
        public class Restaurant
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Cuisine { get; set; }  // Тип кухни
            public string Address { get; set; }
            public string Phone { get; set; }
            public string WorkingHours { get; set; }
            public double Rating { get; set; }    // Рейтинг от 0 до 5
            public string ImageUrl { get; set; }   // Ссылка на фото
            public List<string> Tags { get; set; } = new(); // Особенности (Wi-Fi, парковка и т.д.)
            public bool IsOpenNow { get; set; }
            public double MapPositionX { get; set; } // Для простой карты (0-100%)
            public double MapPositionY { get; set; }
        }

            public List<Restaurant> Restaurants { get; set; }

            // Средний рейтинг всех ресторанов
            public double AverageRating => Restaurants.Average(r => r.Rating);

            public void OnGet()
            {
                Restaurants = GetSampleRestaurants();
            }

            private List<Restaurant> GetSampleRestaurants()
            {
                return new List<Restaurant>
            {
                new Restaurant
                {
                    Id = 1,
                    Name = "Домашний уют - Центр",
                    Cuisine = "Русская, Европейская",
                    Address = "ул. Тверская, 15, Москва",
                    Phone = "+7 (999) 123-45-67",
                    WorkingHours = "Пн-Вс: 12:00 - 23:00",
                    Rating = 4.7,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Ресторан+Центр",
                    Tags = new List<string> { "Wi-Fi", "Парковка", "Детское меню", "Живая музыка" },
                    IsOpenNow = true,
                    MapPositionX = 30,
                    MapPositionY = 40
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "Домашний уют - Парк",
                    Cuisine = "Итальянская, Средиземноморская",
                    Address = "ул. Парковая, 5, Москва",
                    Phone = "+7 (999) 234-56-78",
                    WorkingHours = "Пн-Вс: 11:00 - 22:00",
                    Rating = 4.9,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Ресторан+Парк",
                    Tags = new List<string> { "Wi-Fi", "Летняя веранда", "Детская комната", "Вегетарианское меню" },
                    IsOpenNow = true,
                    MapPositionX = 60,
                    MapPositionY = 30
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Домашний уют - Бизнес",
                    Cuisine = "Азиатская, Фьюжн",
                    Address = "пр. Мира, 45, Москва",
                    Phone = "+7 (999) 345-67-89",
                    WorkingHours = "Пн-Пт: 09:00 - 21:00, Сб-Вс: 12:00 - 20:00",
                    Rating = 4.5,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Ресторан+Бизнес",
                    Tags = new List<string> { "Wi-Fi", "Бизнес-ланч", "Переговорная", "Кофе с собой" },
                    IsOpenNow = false,
                    MapPositionX = 45,
                    MapPositionY = 60
                },
                new Restaurant
                {
                    Id = 4,
                    Name = "Домашний уют - У озера",
                    Cuisine = "Рыбная, Европейская",
                    Address = "ул. Набережная, 10, Москва",
                    Phone = "+7 (999) 456-78-90",
                    WorkingHours = "Пн-Вс: 12:00 - 00:00",
                    Rating = 4.8,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Ресторан+У+озера",
                    Tags = new List<string> { "Wi-Fi", "Вид на озеро", "Кальян", "VIP-комнаты" },
                    IsOpenNow = true,
                    MapPositionX = 75,
                    MapPositionY = 70
                }
            };
            
        }
    }
}
