using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileTrainerRepository : ITrainerRepository
    {
        private readonly FileHandler<Trainer> fileHandler;

        public FileTrainerRepository(string filePath)
        {
            fileHandler =
                new FileHandler<Trainer>(filePath);
        }

        public List<Trainer> GetTrainers()
        {
            return fileHandler.Read();
        }

        public Trainer? GetTrainerById(int id)
        {
            return GetTrainers()
                .FirstOrDefault(trainer =>
                    trainer.Id == id);
        }

        public bool AddTrainer(Trainer trainer)
        {
            List<Trainer> trainers = GetTrainers();

            trainer.Id = trainers
                .Select(t => t.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            trainers.Add(trainer);

            fileHandler.Save(trainers);

            return true;
        }

        public bool UpdateTrainer(Trainer trainer)
        {
            List<Trainer> trainers = GetTrainers();

            Trainer? existingTrainer =
                trainers.FirstOrDefault(t =>
                    t.Id == trainer.Id);

            if (existingTrainer == null)
            {
                return false;
            }

            existingTrainer.Name = trainer.Name;

            existingTrainer.Age = trainer.Age;

            existingTrainer.Weight = trainer.Weight;

            existingTrainer.Height = trainer.Height;

            existingTrainer.Specialty =
                trainer.Specialty;

            existingTrainer.IsPersonalTrainer =
                trainer.IsPersonalTrainer;

            fileHandler.Save(trainers);

            return true;
        }

        public bool DeleteTrainer(int id)
        {
            List<Trainer> trainers = GetTrainers();

            Trainer? trainer = trainers
                .FirstOrDefault(t => t.Id == id);

            if (trainer == null)
            {
                return false;
            }

            trainers.Remove(trainer);

            fileHandler.Save(trainers);

            return true;
        }
    }
}
