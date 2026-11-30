using System;
using System.Collections.Generic;

namespace WebApplication4.Models;

public partial class Person
{
    public int PersonId { get; set; }

    public string FullName { get; set; } = null!;

    public string PreferredName { get; set; } = null!;

    public string SearchName { get; set; } = null!;

    public bool IsPermittedToLogon { get; set; }

    public string? LogonName { get; set; }

    public bool IsExternalLogonProvider { get; set; }

    public byte[]? HashedPassword { get; set; }

    public bool IsSystemUser { get; set; }

    public bool IsEmployee { get; set; }

    public bool IsSalesperson { get; set; }

    public string? UserPreferences { get; set; }

    public string? PhoneNumber { get; set; }

    public string? FaxNumber { get; set; }

    public string? EmailAddress { get; set; }

    public byte[]? Photo { get; set; }

    public string? CustomFields { get; set; }

    public string? OtherLanguages { get; set; }

    public int LastEditedBy { get; set; }

    public virtual ICollection<Customer> CustomerAlternateContactPeople { get; set; } = new List<Customer>();

    public virtual ICollection<Customer> CustomerLastEditedByNavigations { get; set; } = new List<Customer>();

    public virtual ICollection<Customer> CustomerPrimaryContactPeople { get; set; } = new List<Customer>();

    public virtual ICollection<Person> InverseLastEditedByNavigation { get; set; } = new List<Person>();

    public virtual Person LastEditedByNavigation { get; set; } = null!;

    public virtual ICollection<Order> OrderContactPeople { get; set; } = new List<Order>();

    public virtual ICollection<Order> OrderLastEditedByNavigations { get; set; } = new List<Order>();

    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();

    public virtual ICollection<Order> OrderPickedByPeople { get; set; } = new List<Order>();

    public virtual ICollection<Order> OrderSalespersonPeople { get; set; } = new List<Order>();
}
