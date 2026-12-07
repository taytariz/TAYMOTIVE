
using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace TaymotiveController.Data
{
    public class DataMigration
    {
        private readonly DatabaseConnection database;

        public DataMigration()
        {
            database = new DatabaseConnection();
        }

        public void Migrate(string folderPath)
        {
            using MySqlConnection connection =
                database.GetConnection();

            connection.Open();

            using MySqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                JsonElement users =
                    ReadJson(folderPath, "users.json");

                JsonElement trainers =
                    ReadJson(folderPath, "trainers.json");

                MigrateUsers(connection, transaction, users);

                MigrateTrainers(connection, transaction, trainers);

                MigrateRoutines(connection, transaction, users);

                MigrateMeasurements(
                    connection, transaction, folderPath);

                MigrateVisits(
                    connection, transaction, folderPath);

                MigrateFitnessGoals(
                    connection, transaction, folderPath);

                MigrateBadges(
                    connection, transaction, folderPath);

                MigrateRoutineProgress(
                    connection, transaction, folderPath);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static JsonElement ReadJson(
            string folderPath,
            string fileName)
        {
            string path = Path.Combine(folderPath, fileName);

            using JsonDocument document =
                JsonDocument.Parse(File.ReadAllText(path));

            return document.RootElement.Clone();
        }

        private static object GetValue(
            JsonElement record,
            string property)
        {
            if (!record.TryGetProperty(
                property, out JsonElement value))
            {
                throw new InvalidDataException(
                    $"No se encontro el atributo {property}.");
            }

            return value.ValueKind switch
            {
                JsonValueKind.String =>
                    value.GetString() ?? string.Empty,

                JsonValueKind.Number =>
                    value.GetDouble(),

                JsonValueKind.True => true,

                JsonValueKind.False => false,

                JsonValueKind.Null => DBNull.Value,

                _ => throw new InvalidDataException(
                    $"Tipo de dato no compatible: {property}")
            };
        }

        private static object GetDate(
            JsonElement record,
            string property)
        {
            JsonElement value = record.GetProperty(property);

            if (value.ValueKind == JsonValueKind.Null)
            {
                return DBNull.Value;
            }

            return value.GetDateTime();
        }

        private static void AddParameter(
            MySqlCommand command,
            string name,
            object value)
        {
            command.Parameters.AddWithValue(name, value);
        }

        private static void MigrateUsers(
            MySqlConnection connection,
            MySqlTransaction transaction,
            JsonElement users)
        {
            foreach (JsonElement user in users.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Users
                    (
                        Id, Name, Age, Weight, Height,
                        Username, Password, Goal, Role,
                        ActivationCodeHash,
                        ActivationCodeExpiration,
                        IsActivated, IsActive
                    )
                    VALUES
                    (
                        @Id, @Name, @Age, @Weight, @Height,
                        @Username, @Password, @Goal, @Role,
                        @ActivationCodeHash,
                        @ActivationCodeExpiration,
                        @IsActivated, @IsActive
                    )";

                string role;

                if (user.TryGetProperty(
                    "Role", out JsonElement roleValue))
                {
                    role = roleValue.GetString() ?? "User";
                }
                else
                {
                    role = user.GetProperty("IsAdmin").GetBoolean()
                        ? "Admin"
                        : "User";
                }

                if (role != "Admin" &&
                    role != "User" &&
                    role != "PaymentAdmin")
                {
                    throw new InvalidDataException(
                        $"Rol no valido: {role}");
                }

                bool isActive =
                    !user.TryGetProperty(
                        "IsActive", out JsonElement activeValue)
                    || activeValue.GetBoolean();

                AddParameter(command, "@Id",
                    GetValue(user, "Id"));

                AddParameter(command, "@Name",
                    GetValue(user, "Name"));

                AddParameter(command, "@Age",
                    GetValue(user, "Age"));

                AddParameter(command, "@Weight",
                    GetValue(user, "Weight"));

                AddParameter(command, "@Height",
                    GetValue(user, "Height"));

                AddParameter(command, "@Username",
                    GetValue(user, "Username"));

                AddParameter(command, "@Password",
                    GetValue(user, "Password"));

                AddParameter(command, "@Goal",
                    GetValue(user, "Goal"));

                AddParameter(command, "@Role", role);

                AddParameter(command, "@ActivationCodeHash",
                    GetValue(user, "ActivationCodeHash"));

                AddParameter(command, "@ActivationCodeExpiration",
                    GetDate(user, "ActivationCodeExpiration"));

                AddParameter(command, "@IsActivated",
                    GetValue(user, "IsActivated"));

                AddParameter(command, "@IsActive", isActive);

                command.ExecuteNonQuery();
            }
        }

        private static void MigrateTrainers(
            MySqlConnection connection,
            MySqlTransaction transaction,
            JsonElement trainers)
        {
            foreach (JsonElement trainer in
                trainers.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Trainers
                    (
                        Id, Name, Age, Weight, Height,
                        Specialty, IsPersonalTrainer
                    )
                    VALUES
                    (
                        @Id, @Name, @Age, @Weight, @Height,
                        @Specialty, @IsPersonalTrainer
                    )";

                AddParameter(command, "@Id",
                    GetValue(trainer, "Id"));

                AddParameter(command, "@Name",
                    GetValue(trainer, "Name"));

                AddParameter(command, "@Age",
                    GetValue(trainer, "Age"));

                AddParameter(command, "@Weight",
                    GetValue(trainer, "Weight"));

                AddParameter(command, "@Height",
                    GetValue(trainer, "Height"));

                AddParameter(command, "@Specialty",
                    GetValue(trainer, "Specialty"));

                AddParameter(command, "@IsPersonalTrainer",
                    GetValue(trainer, "IsPersonalTrainer"));

                command.ExecuteNonQuery();
            }
        }

        private static void MigrateRoutines(
            MySqlConnection connection,
            MySqlTransaction transaction,
            JsonElement users)
        {
            foreach (JsonElement user in users.EnumerateArray())
            {
                foreach (JsonElement routine in
                    user.GetProperty("Routines").EnumerateArray())
                {
                    InsertRoutine(
                        connection, transaction, user, routine);
                }
            }
        }

        private static void InsertRoutine(
            MySqlConnection connection,
            MySqlTransaction transaction,
            JsonElement user,
            JsonElement routine)
        {
            using MySqlCommand command =
                connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText = @"
                INSERT INTO Routines
                (
                    Id, UserId, TrainerId, Name,
                    Description, Duration, StartDate,
                    EndDate, Sets, Repetitions
                )
                VALUES
                (
                    @Id, @UserId, @TrainerId, @Name,
                    @Description, @Duration, @StartDate,
                    @EndDate, @Sets, @Repetitions
                )";

            int trainerId =
                routine.GetProperty("TrainerId").GetInt32();

            object trainerValue = trainerId == 0
                ? DBNull.Value
                : trainerId;

            int sets = routine.TryGetProperty(
                "Sets", out JsonElement setsValue)
                ? setsValue.GetInt32()
                : 0;

            int repetitions = routine.TryGetProperty(
                "Repetitions", out JsonElement repetitionsValue)
                ? repetitionsValue.GetInt32()
                : 0;

            AddParameter(command, "@Id",
                GetValue(routine, "Id"));

            AddParameter(command, "@UserId",
                GetValue(user, "Id"));

            AddParameter(command, "@TrainerId", trainerValue);

            AddParameter(command, "@Name",
                GetValue(routine, "Name"));

            AddParameter(command, "@Description",
                GetValue(routine, "Description"));

            AddParameter(command, "@Duration",
                GetValue(routine, "Duration"));

            AddParameter(command, "@StartDate",
                GetDate(routine, "StartDate"));

            AddParameter(command, "@EndDate",
                GetDate(routine, "EndDate"));

            AddParameter(command, "@Sets", sets);

            AddParameter(command, "@Repetitions", repetitions);

            command.ExecuteNonQuery();
        }

        private static void MigrateMeasurements(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string folderPath)
        {
            JsonElement records =
                ReadJson(folderPath, "measurements.json");

            foreach (JsonElement record in records.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Measurements
                    (
                        Id, UserId, MeasurementDate,
                        Weight, Height, BMI
                    )
                    VALUES
                    (
                        @Id, @UserId, @MeasurementDate,
                        @Weight, @Height, @BMI
                    )";

                AddParameter(command, "@Id",
                    GetValue(record, "Id"));

                AddParameter(command, "@UserId",
                    GetValue(record, "UserId"));

                AddParameter(command, "@MeasurementDate",
                    GetDate(record, "MeasurementDate"));

                AddParameter(command, "@Weight",
                    GetValue(record, "Weight"));

                AddParameter(command, "@Height",
                    GetValue(record, "Height"));

                AddParameter(command, "@BMI",
                    GetValue(record, "BMI"));

                command.ExecuteNonQuery();
            }
        }

        private static void MigrateVisits(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string folderPath)
        {
            JsonElement records =
                ReadJson(folderPath, "visits.json");

            foreach (JsonElement record in records.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Visits
                    (
                        Id, UserId, VisitDate, ClassName
                    )
                    VALUES
                    (
                        @Id, @UserId, @VisitDate, @ClassName
                    )";

                AddParameter(command, "@Id",
                    GetValue(record, "Id"));

                AddParameter(command, "@UserId",
                    GetValue(record, "UserId"));

                AddParameter(command, "@VisitDate",
                    GetDate(record, "VisitDate"));

                AddParameter(command, "@ClassName",
                    GetValue(record, "ClassName"));

                command.ExecuteNonQuery();
            }
        }

        private static void MigrateFitnessGoals(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string folderPath)
        {
            JsonElement records =
                ReadJson(folderPath, "fitnessgoals.json");

            foreach (JsonElement record in records.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO FitnessGoals
                    (
                        Id, UserId, GoalType, InitialValue,
                        TargetValue, CurrentValue,
                        StartDate, EndDate, IsCompleted
                    )
                    VALUES
                    (
                        @Id, @UserId, @GoalType, @InitialValue,
                        @TargetValue, @CurrentValue,
                        @StartDate, @EndDate, @IsCompleted
                    )";

                AddParameter(command, "@Id",
                    GetValue(record, "Id"));

                AddParameter(command, "@UserId",
                    GetValue(record, "UserId"));

                AddParameter(command, "@GoalType",
                    GetValue(record, "GoalType"));

                AddParameter(command, "@InitialValue",
                    GetValue(record, "InitialValue"));

                AddParameter(command, "@TargetValue",
                    GetValue(record, "TargetValue"));

                AddParameter(command, "@CurrentValue",
                    GetValue(record, "CurrentValue"));

                AddParameter(command, "@StartDate",
                    GetDate(record, "StartDate"));

                AddParameter(command, "@EndDate",
                    GetDate(record, "EndDate"));

                AddParameter(command, "@IsCompleted",
                    GetValue(record, "IsCompleted"));

                command.ExecuteNonQuery();
            }
        }

        private static void MigrateBadges(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string folderPath)
        {
            JsonElement records =
                ReadJson(folderPath, "badges.json");

            foreach (JsonElement record in records.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO Badges
                    (
                        Id, UserId, Name, Description,
                        BadgeType, AwardedDate
                    )
                    VALUES
                    (
                        @Id, @UserId, @Name, @Description,
                        @BadgeType, @AwardedDate
                    )";

                AddParameter(command, "@Id",
                    GetValue(record, "Id"));

                AddParameter(command, "@UserId",
                    GetValue(record, "UserId"));

                AddParameter(command, "@Name",
                    GetValue(record, "Name"));

                AddParameter(command, "@Description",
                    GetValue(record, "Description"));

                AddParameter(command, "@BadgeType",
                    GetValue(record, "BadgeType"));

                AddParameter(command, "@AwardedDate",
                    GetDate(record, "AwardedDate"));

                command.ExecuteNonQuery();
            }
        }

        private static void MigrateRoutineProgress(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string folderPath)
        {
            JsonElement records =
                ReadJson(folderPath, "routine_progress.json");

            foreach (JsonElement record in records.EnumerateArray())
            {
                using MySqlCommand command =
                    connection.CreateCommand();

                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO RoutineProgress
                    (
                        Id, UserId, RoutineId,
                        ExerciseName, Weight, ProgressDate
                    )
                    VALUES
                    (
                        @Id, @UserId, @RoutineId,
                        @ExerciseName, @Weight, @ProgressDate
                    )";

                AddParameter(command, "@Id",
                    GetValue(record, "Id"));

                AddParameter(command, "@UserId",
                    GetValue(record, "UserId"));

                AddParameter(command, "@RoutineId",
                    GetValue(record, "RoutineId"));

                AddParameter(command, "@ExerciseName",
                    GetValue(record, "ExerciseName"));

                AddParameter(command, "@Weight",
                    GetValue(record, "Weight"));

                AddParameter(command, "@ProgressDate",
                    GetDate(record, "ProgressDate"));

                command.ExecuteNonQuery();
            }
        }
    }
}
