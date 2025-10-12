using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;

namespace MyApp.BlazorUI.Validators;

public class EditUserDialogValidator : AbstractValidator<EditUserDialog.EditUserModel>
{
    public EditUserDialogValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama wajib diisi")
            .MinimumLength(3).WithMessage("Nama minimal harus 3 karakter")
            .MaximumLength(100).WithMessage("Nama maksimal 100 karakter")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Nama hanya boleh berisi huruf dan spasi");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email wajib diisi")
            .EmailAddress().WithMessage("Format email tidak valid")
            .MaximumLength(100).WithMessage("Email maksimal 100 karakter");

        // Password optional, tapi jika diisi harus memenuhi kriteria
        When(x => !string.IsNullOrWhiteSpace(x.Password), () =>
        {
            RuleFor(x => x.Password)
                .MinimumLength(8).WithMessage("Password minimal harus 8 karakter")
                .MaximumLength(100).WithMessage("Password maksimal 100 karakter")
                .Matches(@"^(?=.*[a-z])").WithMessage("Password harus mengandung minimal satu huruf kecil")
                .Matches(@"^(?=.*[A-Z])").WithMessage("Password harus mengandung minimal satu huruf besar")
                .Matches(@"^(?=.*\d)").WithMessage("Password harus mengandung minimal satu angka")
                .Matches(@"^(?=.*[@$!%*?&#])").WithMessage("Password harus mengandung minimal satu karakter spesial (@$!%*?&#)");
        });
    }
}