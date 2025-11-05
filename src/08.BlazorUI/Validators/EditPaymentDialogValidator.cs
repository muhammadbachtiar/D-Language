using FluentValidation;
using MyApp.BlazorUI.Models; 

namespace MyApp.BlazorUI.Validators 
{
    public class EditPaymentDialogValidator : AbstractValidator<EditPaymentModel>
    {
        public EditPaymentDialogValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Nama metode pembayaran wajib diisi")
                .MinimumLength(2).WithMessage("Nama harus minimal 2 karakter")
                .MaximumLength(100).WithMessage("Nama tidak boleh melebihi 100 karakter");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("URL gambar wajib diisi");
        }
    }
}