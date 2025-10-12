using FluentValidation;
using MyApp.BlazorUI.Components.Pages.Admin;

namespace MyApp.BlazorUI.Validators;

public class AddUserDialogValidator : AbstractValidator<AddUserDialog.AddUserModel>
{
    public AddUserDialogValidator()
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

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password wajib diisi")
            .MinimumLength(8).WithMessage("Password minimal harus 8 karakter")
            .MaximumLength(100).WithMessage("Password maksimal 100 karakter")
            .Matches(@"^(?=.*[a-z])").WithMessage("Password harus mengandung minimal satu huruf kecil")
            .Matches(@"^(?=.*[A-Z])").WithMessage("Password harus mengandung minimal satu huruf besar")
            .Matches(@"^(?=.*\d)").WithMessage("Password harus mengandung minimal satu angka")
            .Matches(@"^(?=.*[@$!%*?&#])").WithMessage("Password harus mengandung minimal satu karakter spesial (@$!%*?&#)");
    }
}