using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Persons.GetAllPersons
{
    public class GetAllPersonsResponse
    {
        public int Id { get; set; }
        public string FirstName { get;  set; }
        public string LastName { get;  set; }
        public string NationalCode { get;  set; }
        public DateOnly? BirthDate { get;  set; }
    }
}
