namespace AgroMarket.Entity;
using System.Net.Mail;

public class Buyer
{
    private int _buyerId;
    private string _buisnessname;
    private string _contact_email;
    private string _city;

    public Buyer(String _buisnessname,string _contact_email,string _city)
    {
        this._buisnessname=_buisnessname;
        this._contact_email=_contact_email;
        this._city=_city;

    }
    public int BuyerId { get => _buyerId; set => _buyerId = value; }
    public String BusinessName { 
        get => _buisnessname; 
        set
        {
            if(String.IsNullOrWhiteSpace(value))
                throw new ArgumentException("BusinessName Cannot be a empty or space");
            _buisnessname=value;
        }
        }
    private List<int> orderHistory { get => orderHistory; set => orderHistory = value; }

    public string ContactEmail { 
        get => _contact_email; 
        set{ 
            if(IsValidEmail(value))
                throw new ArgumentException("Enter a vaild email") ;
            _contact_email=value;
        }}
    public string City
    {
        get => _city; 
        set
        {
            if(String.IsNullOrWhiteSpace(value))
                throw new ArgumentException("City Cannot be a empty or space");
            _city=value;
        }
        }
   
   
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