using PetShopAdmin.Models;
using PetShopAdmin.Services;

namespace PetShopAdmin.UI.Forms;

/// <summary>Formularz dodawania i edycji dostawcy.</summary>
public class SupplierEditForm : EditFormBase
{
    private readonly Supplier _supplier;
    private readonly TextBox _company, _nip, _contact, _email, _phone, _address;

    public SupplierEditForm(AppServices services, Supplier? supplier)
        : base(services,
            supplier == null ? "Nowy dostawca" : "Edycja dostawcy",
            "Pola oznaczone * są wymagane. NIP jest weryfikowany sumą kontrolną.")
    {
        _supplier = supplier ?? new Supplier();
        _company = AddField("Nazwa firmy *", NewText(_supplier.CompanyName));
        _nip = AddField("NIP *", NewText(_supplier.Nip, 13));
        _contact = AddField("Osoba kontaktowa", NewText(_supplier.ContactPerson));
        _email = AddField("E-mail", NewText(_supplier.Email));
        _phone = AddField("Telefon", NewText(_supplier.Phone, 20));
        _address = AddField("Adres", NewText(_supplier.Address, 200));
    }

    protected override void SaveChanges()
    {
        _supplier.CompanyName = _company.Text.Trim();
        _supplier.Nip = _nip.Text;
        _supplier.ContactPerson = _contact.Text;
        _supplier.Email = _email.Text;
        _supplier.Phone = _phone.Text;
        _supplier.Address = _address.Text;

        if (_supplier.IsNew) Services.Suppliers.Add(_supplier);
        else Services.Suppliers.Update(_supplier);
    }
}
