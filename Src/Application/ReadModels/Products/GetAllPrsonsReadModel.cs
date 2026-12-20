using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ReadModels.Persons
{
    public class GetAllPrsonsReadModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public DateOnly? BirthDate { get; set; }
    }
}
