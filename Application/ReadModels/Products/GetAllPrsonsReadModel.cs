using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ReadModels.Products
{
    public class GetAllPrsonsReadModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public DateOnly? BirthDate { get; set; }
    }
}
