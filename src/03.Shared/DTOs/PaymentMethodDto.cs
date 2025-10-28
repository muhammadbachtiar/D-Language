using System.ComponentModel.DataAnnotations;

namespace MyApp.Shared.DTOs
{
    public sealed class PaymentMethodDto
    {
        public int Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
    }
    public sealed class CreatePaymentMethodDto
    {
        [Required(ErrorMessage = "Nama metode pembayaran wajib diisi")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama harus antara 2 dan 100 karakter")]
        public string Title { get; set; } = default!;
        
        [Required(ErrorMessage = "URL gambar wajib diisi")]
        public string ImageUrl { get; set; } = default!;
        
        public bool IsActive { get; set; } = true;
    }
    public sealed class UpdatePaymentMethodDto
    {
        [Required(ErrorMessage = "Nama metode pembayaran wajib diisi")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama harus antara 2 dan 100 karakter")]
        public string Title { get; set; } = default!;
        
        [Required(ErrorMessage = "URL gambar wajib diisi")]
        public string ImageUrl { get; set; } = default!;
        
        public bool IsActive { get; set; }
    }
}