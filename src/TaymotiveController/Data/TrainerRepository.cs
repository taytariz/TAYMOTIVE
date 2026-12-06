using System;
using System.Collections.Generic;
using MySqlConnector;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly DatabaseConnection databaseConnection;
        private readonly IRoutineRepository routineRepository;

        public TrainerRepository()
        {
            databaseConnection = new DatabaseConnection();
            routineRepository = new RoutineRepository();
        }

        public List<Trainer> GetTrainers()
        {
            List<Trainer> trainers = new List<Trainer>();

            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, Name, Age, Weight, Height,
                       Specialty, IsPersonalTrainer
                FROM Trainers
                ORDER BY Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            using (MySqlDataReader reader =
                command.ExecuteReader())
            {
                while (reader.Read())
                {
                    trainers.Add(MapTrainer(reader));
                }
            }

            List<Routine> routines =
                routineRepository.GetRoutines();

            foreach (Trainer trainer in trainers)
            {
                trainer.AssignedRoutines =
                    routines.FindAll(routine =>
                        routine.TrainerId == trainer.Id);
            }

            return trainers;
        }

        public Trainer? GetTrainerById(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                SELECT Id, Name, Age, Weight, Height,
                       Specialty, IsPersonalTrainer
                FROM Trainers
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            Trainer? trainer = null;

            using (MySqlDataReader reader =
                command.ExecuteReader())
            {
                if (reader.Read())
                {
                    trainer = MapTrainer(reader);
                }
            }

            if (trainer != null)
            {
                trainer.AssignedRoutines =
                    routineRepository.GetRoutinesByTrainer(id);
            }

            return trainer;
        }

        public bool AddTrainer(Trainer trainer)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                INSERT INTO Trainers
                (
                    Name,
                    Age,
                    Weight,
                    Height,
                    Specialty,
                    IsPersonalTrainer
                )
                VALUES
                (
                    @Name,
                    @Age,
                    @Weight,
                    @Height,
                    @Specialty,
                    @IsPersonalTrainer
                )";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            AddParameters(command, trainer);

            bool inserted =
                command.ExecuteNonQuery() > 0;

            if (inserted)
            {
                trainer.Id =
                    (int)command.LastInsertedId;
            }

            return inserted;
        }

        public bool UpdateTrainer(Trainer trainer)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                UPDATE Trainers
                SET Name = @Name,
                    Age = @Age,
                    Weight = @Weight,
                    Height = @Height,
                    Specialty = @Specialty,
                    IsPersonalTrainer = @IsPersonalTrainer
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Id",
                trainer.Id
            );

            AddParameters(command, trainer);

            return command.ExecuteNonQuery() > 0;
        }

        public bool DeleteTrainer(int id)
        {
            using MySqlConnection connection =
                databaseConnection.GetConnection();

            connection.Open();

            const string query = @"
                DELETE FROM Trainers
                WHERE Id = @Id";

            using MySqlCommand command =
                new MySqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            try
            {
                return command.ExecuteNonQuery() > 0;
            }
            catch (MySqlException exception)
                when (exception.Number == 1451)
            {
                return false;
            }
        }

        private static Trainer MapTrainer(
            MySqlDataReader reader)
        {
            return new Trainer
            {
                Id = reader.GetInt32("Id"),

                Name = reader.GetString("Name"),

                Age = reader.GetInt32("Age"),

                Weight = reader.GetDouble("Weight"),

                Height = reader.GetDouble("Height"),

                Specialty =
                    reader.GetString("Specialty"),

                IsPersonalTrainer =
                    reader.GetBoolean("IsPersonalTrainer")
            };
        }

        private static void AddParameters(
            MySqlCommand command,
            Trainer trainer)
        {
            command.Parameters.AddWithValue(
                "@Name",
                trainer.Name
            );

            command.Parameters.AddWithValue(
                "@Age",
                trainer.Age
            );

            command.Parameters.AddWithValue(
                "@Weight",
                trainer.Weight
            );

            command.Parameters.AddWithValue(
                "@Height",
                trainer.Height
            );

            command.Parameters.AddWithValue(
                "@Specialty",
                trainer.Specialty
            );

            command.Parameters.AddWithValue(
                "@IsPersonalTrainer",
                trainer.IsPersonalTrainer
            );
        }
    }
}