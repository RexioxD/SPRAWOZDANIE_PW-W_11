using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using FluentValidation;

namespace Lab11.Validation
{
    public class RejestracjaRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Imie jest wymagane")]
        [StringLength(50, MinimumLength = 2)]
        public string Imie { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "Nieprawidlowy adres email")]
        public string Email { get; set; } = string.Empty;

        [Range(18, 120, ErrorMessage = "Wiek musi byc miedzy 18 a 120")]
        public int Wiek { get; set; }

        [Required]
        [RegularExpression("^(Uczestnik|Prelegent|Student)$")]
        public string TypUczestnika { get; set; } = string.Empty;

        public string? KodRabatowy { get; set; }

        [Range(0, 5, ErrorMessage = "Mozna wybrac max 5 sesji")]
        public int LiczbaSesji { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
        {
            if (KodRabatowy == "STUDENT-2026" && TypUczestnika != "Student")
                yield return new ValidationResult("Kod STUDENT-2026 jest dostepny tylko dla studentow", new[] { nameof(KodRabatowy), nameof(TypUczestnika) });

            if (TypUczestnika == "Prelegent" && LiczbaSesji > 0)
                yield return new ValidationResult("Prelegent nie wybiera sesji", new[] { nameof(LiczbaSesji) });
        }
    }

    public class RejestracjaValidator : AbstractValidator<RejestracjaRequest>
    {
        private readonly HashSet<string> _kody = ["STUDENT-2026", "EARLY-BIRD", "SPEAKER-VIP"];

        public RejestracjaValidator()
        {
            RuleFor(x => x.Imie).NotEmpty().MinimumLength(2).MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress()
                .Must(e => !e.EndsWith("@tempmail.com"))
                .WithMessage("Tymczasowe adresy email nie sa akceptowane");
            RuleFor(x => x.TypUczestnika).NotEmpty()
                .Must(t => t is "Uczestnik" or "Prelegent" or "Student");
            
            When(x => !string.IsNullOrEmpty(x.KodRabatowy), () =>
                RuleFor(x => x.KodRabatowy).Must(k => _kody.Contains(k!))
                .WithMessage("Nieprawidlowy kod rabatowy"));
            
            RuleFor(x => x.LiczbaSesji).Equal(0)
                .When(x => x.TypUczestnika == "Prelegent")
                .WithMessage("Prelegent nie wybiera sesji");
        }
    }
}
