using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Persons.CreatePerson
{
    public class CreatePersonRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public DateOnly? BirthDate { get; set; }
    }
}
