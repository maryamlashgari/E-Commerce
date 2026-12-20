using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Application.ReadModels.Persons
{
    public class GetPersonByIdReadModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public DateOnly? BirthDate { get; set; }
    }
}
