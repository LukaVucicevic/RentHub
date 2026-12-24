using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using DataLayer;
namespace BusinessLayer2
{
    public class RentalService
    {
        private readonly RentalRepository _repository;

        public RentalService(RentalRepository repository)
        {
            _repository = repository;
        }

        public List<Rental> GetAll()
        {
            return _repository.GetAll();
        }

        public bool Delete(int idRental)
        {
            return _repository.Delete(idRental);
        }

        public decimal CalculateTotal(Rental r)
        {
            var subtotal = r.Days * r.PricePerDay;
            if(r.Days>=7)
            {
                subtotal = subtotal * 0.9m;
            }
            return subtotal;
        }
        public decimal CalculateRevenue(List<Rental> rentals)
        {
            return rentals.Sum(CalculateTotal);
        }

        public bool Add(Rental r)
        {
            if (string.IsNullOrWhiteSpace(r.Customer))
                throw new ArgumentException("Ime i prezime kupca ne sme biti prazno");
            if (string.IsNullOrWhiteSpace(r.CarModel))
                throw new ArgumentException("Model auta ne sme biti prazan");
            if (r.Days<1)
                throw new ArgumentException("Broj dana ne sme biti manji od 1");
            if (r.PricePerDay <= 0)
                throw new ArgumentException("Cena po danu ne sme biti manja od 0");
            r.Customer = r.Customer.Trim();
            r.Customer = r.CarModel.Trim();
            return _repository.Insert(r);
        }
    }
}
