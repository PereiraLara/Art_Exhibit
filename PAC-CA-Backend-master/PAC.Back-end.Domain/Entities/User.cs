using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PAC.Back_end.Domain.Entities;

public enum Niveau
{ 
    Admin,
    User,
    Artist
}
public class User
{
    private User() { }

    public User(Niveau niveau)
    {
        SetNiveau(niveau);
    }
    public User(string email, string password, string username, Niveau? niveau = Niveau.User)
    {
        niveau ??= Niveau.User;
        SetNiveau(niveau.Value);
        SetPassword(password);
        SetUsername(username);
        SetEmail(email);
    }

    public int Id { get; private set; }

    public string Email { get; private set; } = default!;

    public Niveau Niveau { get; private set; } = default!;

    [PasswordPropertyText(true)]
    public string Password { get; private set; } = default!;

    public string Username { get; private set; } = null!;

    // ========================
    // Business Behavior
    // ========================

    public void ChangeUsername(string username)
    {
        SetUsername(username);
    }

    public void ChangeNiveau(Niveau niveau)
    {
        SetNiveau(niveau);
    }
    public void UpdatePassword(string password)
    {
        SetPassword(password);
    }

    // ========================
    // Private Validation
    // ========================

    private void SetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 6)
            throw new ArgumentException("Username must be at least 6 characters long.");

        Username = username;
    }

    private void SetNiveau(Niveau niveau)
    {
        if (!Enum.IsDefined(typeof(Niveau), niveau))
            throw new ArgumentException("Niveau is required.");

        Niveau = niveau;
    }

    private void SetEmail(string email)
    {
        var emailChecker = new System.ComponentModel.DataAnnotations.EmailAddressAttribute();

        if(!emailChecker.IsValid(email))
            throw new ArgumentException("Email is not valid.");
        
        Email = email;
    }

    private void SetPassword( string password) 
    {
        if (password.Length < 6)
            throw new ArgumentException("Password must be at least 6 characters long.");

        Password = password;
    }
}
