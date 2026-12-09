using System.ComponentModel.DataAnnotations;

namespace betterboxd_web.Dtos
{
    public class ReviewDtos

    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public decimal Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    //POST
    public class ReviewCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir film seçin.")]
        public int MovieId { get; set; }

        [Range(0.5, 5.0, ErrorMessage = "Puan 0,5 ile 5 arasında olmalı.")]
        public decimal Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
        public string? Comment { get; set; }
    }

    // PUT /api/reviews/{id} ile gönderilen alanlar (film değiştirilemez)
    public class ReviewUpdateDto
    {
        [Range(0.5, 5.0, ErrorMessage = "Puan 0,5 ile 5 arasında olmalı.")]
        public decimal Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Yorum en fazla 1000 karakter olabilir.")]
        public string? Comment { get; set; }
    }
}

