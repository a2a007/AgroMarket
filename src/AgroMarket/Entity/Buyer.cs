namespace AgroMarket.Entity;
using System.Net.Mail;

class Buyer
{
    private int BuyerId { get => BuyerId; set => BuyerId = value; }
    private String BusinessName { 
        get => BusinessName; 
        set
        {
            if(String.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Cannot be a empty or space");
            value = BusinessName;
        }
        }
    private List<int> orderHistory { get => orderHistory; set => orderHistory = value; }

    public string ContactEmail { 
        get => ContactEmail; 
        set{ 
            if(IsValidEmail(value))
                throw new ArgumentException("Enter a vaild email") ;
            value = ContactEmail;
        }}
   
   static bool IsValidEmail(string? email)
{
    if (string.IsNullOrWhiteSpace(email))
        return false;

    string trimmed = email.Trim();

    if (!MailAddress.TryCreate(trimmed, out MailAddress? parsed))
        return false;

    return parsed.Address == trimmed && parsed.Host.Contains('.');
}
}