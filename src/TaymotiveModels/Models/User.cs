using System;
using System.Collections.Generic;

namespace TaymotiveModels.Models
{
    public class User : Person
    {
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Goal { get; set; } = string.Empty;

    
        public string Role { get; set; } = "User";

       
        public bool IsAdmin
        {
            get => Role == "Admin";
            set
            {
                if (value)
                {
                    Role = "Admin";
                }
                else if (Role == "Admin")
                {
                    Role = "User";
                }
            }
        }

  
        public bool IsPaymentAdmin => Role == "PaymentAdmin";

        // Estado de la cuenta.
        public bool IsActive { get; set; } = true;

        // Codigo de activacion protegido.
        public string ActivationCodeHash { get; set; } =
            string.Empty;

        // Fecha de vencimiento del codigo.
        public DateTime? ActivationCodeExpiration
        {
            get;
            set;
        }

             public bool IsActivated { get; set; } = false;

        public List<Routine> Routines { get; set; } =
            new List<Routine>();

        public User()
        {
        }

        public User(
            int id,
            string name,
            int age,
            double weight,
            double height,
            string username,
            string password,
            string goal)
            : base(id, name, age, weight, height)
        {
            Username = username;
            Password = password;
            Goal = goal;

            Role = "User";
            IsActive = true;

            IsActivated =
                !string.IsNullOrWhiteSpace(password);

            ActivationCodeHash = string.Empty;
            ActivationCodeExpiration = null;
        }
    }
}