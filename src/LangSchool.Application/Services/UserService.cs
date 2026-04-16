using System.Text.RegularExpressions;

namespace LangSchool.Application.Services;
using LangSchool.Application.Domain;

public class UserService
{
    public void ValidateUser(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Name))
            throw new Exception("Ime je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(user.Surname))
            throw new Exception("Prezime je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(user.PhoneNumber))
            throw new Exception("Telefon je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(user.EmailAddress))
            throw new Exception("Email je obavezno polje!");
        
        if (string.IsNullOrWhiteSpace(user.Password))
            throw new Exception("Lozinka je obavezno polje!");
        
        if (user.Gender != Gender.Male && user.Gender != Gender.Female && user.Gender != Gender.Other)
            throw new Exception("Izaberite pol!");
        
        if (user.DateOfBirth == DateTime.MinValue)
            throw new Exception("Datum rođenja je obavezno polje!");

        if (!Regex.IsMatch(user.EmailAddress, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new Exception("Nevažeči email!");

        if (!Regex.IsMatch(user.Name, @"^[a-zA-Z]+$"))
            throw new Exception("Nevažeće ime!");

        if (!Regex.IsMatch(user.Surname, @"^[a-zA-Z]+$"))
            throw new Exception("Nevažeće prezime!");

        if (user.DateOfBirth > DateTime.Now)
            throw new Exception("Datum rođenja ne može biti u budućnosti!");

        if (DateTime.Now.Year - user.DateOfBirth.Year < 18)
            throw new Exception("Korisnik mora imati najmanje 18 godina!");

        if (user.Password.Length < 6)
            throw new Exception("Lozinka mora najmanje imati 6 karaktera!");

        string cleanedPhone = user.PhoneNumber.Replace("+", "").Replace("-", "").Replace(" ", "");
        if (!Regex.IsMatch(cleanedPhone, @"^\d{8,15}$"))
            throw new Exception("Nevažeći broj telefona!");
    }
}