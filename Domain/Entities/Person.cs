using Domain.Entities.BaseEntities;
using Domain.Entities.Validators;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Person : AuditableEntity
    {
        #region properties
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string NationalCode { get; private set; }
        public DateOnly? BirthDate { get; private set; }
        #endregion

        protected Person()
        {
        }

        public static void Validate(string firstName, string lastName, string nationalCode, DateOnly? birthDate)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainValidationException("FirstName can't be emplty.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainValidationException("LastName can't be emplty.");

            if (!NationalCodeValidator.IsValid(nationalCode))
            {
                throw new DomainValidationException("NationalCode is invalid.");
            }
            if (birthDate.HasValue && birthDate > DateOnly.FromDateTime(DateTime.Today))
                throw new DomainValidationException("BirthDate is invalid.");
        }

        public Person(string firstName, string lastName, string nationalCode, DateOnly? birthDate)
        {
            Validate(firstName, lastName, nationalCode, birthDate);

            FirstName = firstName;
            LastName = lastName;
            NationalCode = nationalCode;
            BirthDate = birthDate;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string firstName, string lastName, string nationalCode, DateOnly? birthDate)
        {
            if (firstName == FirstName &&
                lastName == LastName &&
                nationalCode == NationalCode &&
                birthDate == BirthDate)
                return;
            Validate(firstName, lastName, nationalCode, birthDate);

            FirstName = firstName;
            LastName = lastName;
            NationalCode = nationalCode;
            BirthDate = birthDate;
            ModifiedAt = DateTime.UtcNow;
        }

        public void Delete()
        {
            if (IsDeleted)
                return;
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }
    }
}
