using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Forms;

/// <summary>Formularz dodawania i edycji klienta.</summary>
public class CustomerEditForm : EditFormBase
{
    private readonly Customer _customer;
    private readonly TextBox _first, _last, _email, _phone, _address;

    public CustomerEditForm(AppServices services, Customer? customer)
        : base(services,
            customer == null ? "Nowy klient" : "Edycja klienta",
            "Wymagane jest imię, nazwisko oraz e-mail lub telefon.")
    {
        _customer = customer ?? new Customer();
        _first = AddField("Imię *", NewText(_customer.FirstName, 60));
        _last = AddField("Nazwisko *", NewText(_customer.LastName, 80));
        _email = AddField("E-mail", NewText(_customer.Email));
        _phone = AddField("Telefon", NewText(_customer.Phone, 20));
        _address = AddField("Adres dostawy", NewText(_customer.Address, 200));
    }

    protected override void SaveChanges()
    {
        _customer.FirstName = _first.Text;
        _customer.LastName = _last.Text;
        _customer.Email = _email.Text;
        _customer.Phone = _phone.Text;
        _customer.Address = _address.Text;

        if (_customer.IsNew) Services.Customers.Add(_customer);
        else Services.Customers.Update(_customer);
    }
}
