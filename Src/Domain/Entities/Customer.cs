using Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations; **Your Domain should ideally not depend on DataAnnotations
using System.Text;

namespace Domain.Entities
{
    public class Customer : AuditableEntity
    {
        #region properties
        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        //[EmailAddress] **Your Domain should ideally not depend on DataAnnotations
        public string Email { get; private set; }
        #endregion
        protected Customer()
        {
        }

        private static void Validate(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new InvalidOperationException("Customer first name is required.");
            if (string.IsNullOrWhiteSpace(lastName))
                throw new InvalidOperationException("Customer last name is required.");
            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidOperationException("Customer email is required.");
        }

        public Customer(string firstName, string lastName, string email)
        {
            Validate(firstName, lastName, email);
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim();
            CreatedAt = DateTime.Now;
        }

        public void Update(string firstName, string lastName, string email)
        {
            Validate(firstName, lastName, email);
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Email = email.Trim();
            ModifiedAt = DateTime.Now;
        }
    }
}
