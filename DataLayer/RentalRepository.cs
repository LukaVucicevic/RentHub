using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Entities;

using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataLayer
{
    public class RentalRepository
    {
        public bool Insert(Rental entity)
        {
            using (SqlConnection sqlConnection = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RentHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "INSERT INTO Rentals( Customer, CarModel,StartDate,Days,PricePerDay) " +
                    "values(@Customer, @CarModel, @StartDate, @Days, @PricePerDay)";
                
                sqlCommand.Parameters.AddWithValue("@Customer", entity.Customer);
                sqlCommand.Parameters.AddWithValue("@CarModel", entity.CarModel);
                sqlCommand.Parameters.AddWithValue("@StartDate", entity.StartDate);
                sqlCommand.Parameters.AddWithValue("@Days", entity.Days);
                sqlCommand.Parameters.AddWithValue("@PricePerDay", entity.PricePerDay);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }
        public List<Rental> GetAll()
        {
            List<Rental> lista = new List<Rental>();
            using (SqlConnection sqlConnection = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RentHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Rentals Order By StartDate ASC";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Rental rental = new Rental();
                    rental.IdRental = sqlDataReader.GetInt32(0);
                    rental.Customer = sqlDataReader.GetString(1);
                    rental.CarModel = sqlDataReader.GetString(2);
                    rental.StartDate = sqlDataReader.GetDateTime(3);
                    rental.Days = sqlDataReader.GetInt32(4);
                    rental.PricePerDay = sqlDataReader.GetDecimal(5);
                    lista.Add(rental);
                }
            }
            return lista;
        }
        public bool Delete(int IdRental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=RentHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Rentals WHERE Id=@x; " +
                    "DELETE FROM Rentals WHERE Id=@x";
                sqlCommand.Parameters.AddWithValue("@x", IdRental);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }
    }
}
