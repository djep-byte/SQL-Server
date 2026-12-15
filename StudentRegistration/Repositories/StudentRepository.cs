using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using StudentRegistration.Models;

namespace StudentRegistration.Repositories
{
    public class StudentRepository
    {
        private readonly string connectionString =
            @"Server=localhost\SQLEXPRESS;Database=StudentRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();

            using var connection = new SqlConnection(connectionString);
            connection.Open();

            string query = @"
                SELECT s.StudentId, s.NIM, s.Name,
                       p.ProgramName, s.BirthDate,
                       s.Address, s.PhoneNumber
                FROM Students s
                INNER JOIN Programs p
                    ON s.ProgramId = p.ProgramId
                ORDER BY s.StudentId";

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                students.Add(new Student
                {
                    StudentId = reader.GetInt32(0),
                    NIM = reader.GetString(1),
                    Name = reader.GetString(2),
                    ProgramName = reader.GetString(3),
                    BirthDate = reader.IsDBNull(4)
                        ? null : reader.GetDateTime(4),
                    Address = reader.IsDBNull(5)
                        ? null : reader.GetString(5),
                    PhoneNumber = reader.IsDBNull(6)
                        ? null : reader.GetString(6)
                });
            }

            return students;
        }
    }
}