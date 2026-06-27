using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Lab11.Framework;

namespace Lab11.Framework
{
    public class Pracownik
    {
        [DisplayName("Imie")]
        [Required(ErrorMessage = "Imie jest wymagane")]
        [MaxLength(50)]
        [DisplayOrder(1)]
        public string Imie { get; set; } = "";

        [DisplayName("Nazwisko")]
        [Required]
        [MaxLength(50)]
        [DisplayOrder(2)]
        public string Nazwisko { get; set; } = "";

        [DisplayName("Adres email")]
        [Required]
        [EmailAddress]
        [DisplayOrder(3)]
        public string Email { get; set; } = "";

        [DisplayName("Wiek")]
        [Range(18, 100, ErrorMessage = "Wiek musi byc miedzy 18 a 100")]
        [DisplayOrder(4)]
        public int Wiek { get; set; }

        [DisplayName("Pensja (PLN)")]
        [Range(0, 1_000_000)]
        [DisplayOrder(5)]
        public decimal Pensja { get; set; }
    }

    public record PropertyMetadata
    {
        public PropertyInfo Property { get; init; } = null!;
        public string DisplayName { get; init; } = "";
        public bool IsRequired { get; init; }
        public RangeAttribute? Range { get; init; }
        public MaxLengthAttribute? MaxLength { get; init; }
        public bool IsEmail { get; init; }
        public int Order { get; init; }
    }

    public static class MetadataReader
    {
        public static List<PropertyMetadata> CzytajMetadane<T>()
        {
            Type typ = typeof(T);
            var wynik = new List<PropertyMetadata>();
            foreach (PropertyInfo prop in typ.GetProperties())
            {
                var displayName = prop.GetCustomAttribute<DisplayNameAttribute>();
                var order = prop.GetCustomAttribute<DisplayOrderAttribute>();
                wynik.Add(new PropertyMetadata
                {
                    Property = prop,
                    DisplayName = displayName?.Name ?? prop.Name,
                    IsRequired = prop.GetCustomAttribute<RequiredAttribute>() is not null,
                    Range = prop.GetCustomAttribute<RangeAttribute>(),
                    MaxLength = prop.GetCustomAttribute<MaxLengthAttribute>(),
                    IsEmail = prop.GetCustomAttribute<EmailAddressAttribute>() is not null,
                    Order = order?.Order ?? 999
                });
            }
            return wynik.OrderBy(m => m.Order).ToList();
        }
    }

    public static class AtrybutValidator
    {
        public static List<string> Waliduj(object obiekt)
        {
            var bledy = new List<string>();
            Type typ = obiekt.GetType();
            foreach (PropertyInfo prop in typ.GetProperties())
            {
                object? wartosc = prop.GetValue(obiekt);
                string nazwa = prop.GetCustomAttribute<DisplayNameAttribute>()?.Name ?? prop.Name;

                var required = prop.GetCustomAttribute<RequiredAttribute>();
                if (required is not null && (wartosc is null || (wartosc is string s && string.IsNullOrWhiteSpace(s))))
                {
                    bledy.Add(required.ErrorMessage ?? $"{nazwa} jest wymagane");
                    continue;
                }

                var range = prop.GetCustomAttribute<RangeAttribute>();
                if (range is not null && wartosc is not null)
                {
                    double liczba = Convert.ToDouble(wartosc);
                    if (liczba < range.Min || liczba > range.Max)
                        bledy.Add(range.ErrorMessage ?? $"{nazwa} musi byc miedzy {range.Min} a {range.Max}");
                }

                var maxLen = prop.GetCustomAttribute<MaxLengthAttribute>();
                if (maxLen is not null && wartosc is string tekst && tekst.Length > maxLen.Length)
                    bledy.Add($"{nazwa}: max {maxLen.Length} znakow");

                if (prop.GetCustomAttribute<EmailAddressAttribute>() is not null && wartosc is string email && (!email.Contains('@') || !email.Contains('.')))
                    bledy.Add($"{nazwa}: niepoprawny format email");
            }
            return bledy;
        }
    }
}
