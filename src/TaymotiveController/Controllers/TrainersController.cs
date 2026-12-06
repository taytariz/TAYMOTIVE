using System;
using System.Collections.Generic;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class TrainersController
    {
        private readonly ITrainerRepository repository;

        // Constructor para MySQL.
        public TrainersController()
            : this(new TrainerRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public TrainersController(string filePath)
            : this(new FileTrainerRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public TrainersController(
            ITrainerRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public List<Trainer> GetTrainers()
        {
            return repository.GetTrainers();
        }

        public int GetTotalTrainers()
        {
            return GetTrainers().Count;
        }

        public Trainer? GetTrainerById(int id)
        {
            return repository.GetTrainerById(id);
        }

        public bool RegisterTrainer(
            string name,
            int age,
            double weight,
            double height,
            string specialty,
            bool isPersonalTrainer)
        {
            if (!IsValidTrainer(
                name,
                age,
                weight,
                height,
                specialty))
            {
                return false;
            }

            Trainer trainer = new Trainer(
                0,
                name.Trim(),
                age,
                weight,
                height,
                specialty.Trim(),
                isPersonalTrainer
            );

            return repository.AddTrainer(trainer);
        }

        public bool UpdateTrainer(
            int id,
            string name,
            int age,
            double weight,
            double height,
            string specialty,
            bool isPersonalTrainer)
        {
            if (id <= 0 ||
                !IsValidTrainer(
                    name,
                    age,
                    weight,
                    height,
                    specialty))
            {
                return false;
            }

            Trainer? trainer =
                repository.GetTrainerById(id);

            if (trainer == null)
            {
                return false;
            }

            trainer.Name = name.Trim();

            trainer.Age = age;

            trainer.Weight = weight;

            trainer.Height = height;

            trainer.Specialty = specialty.Trim();

            trainer.IsPersonalTrainer =
                isPersonalTrainer;

            return repository.UpdateTrainer(trainer);
        }

        public bool DeleteTrainer(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return repository.DeleteTrainer(id);
        }

        private static bool IsValidTrainer(
            string name,
            int age,
            double weight,
            double height,
            string specialty)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   !string.IsNullOrWhiteSpace(specialty) &&
                   age > 0 &&
                   double.IsFinite(weight) &&
                   double.IsFinite(height) &&
                   weight > 0 &&
                   height > 0;
        }
    }
}