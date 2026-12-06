using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class RoutinesController
    {
        private readonly IRoutineRepository repository;
        private readonly IUserRepository userRepository;

        // Constructor para MySQL.
        public RoutinesController()
            : this(
                new RoutineRepository(),
                new UserRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public RoutinesController(string filePath)
            : this(
                new FileRoutineRepository(filePath),
                new FileUserRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public RoutinesController(
            IRoutineRepository repository,
            IUserRepository userRepository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));

            this.userRepository = userRepository
                ?? throw new ArgumentNullException(
                    nameof(userRepository));
        }

        public List<User> GetUsers()
        {
            return userRepository.GetUsers();
        }

        public List<Routine> GetRoutines()
        {
            return repository.GetRoutines();
        }

        public int GetTotalRoutines()
        {
            return GetRoutines().Count;
        }

        public List<Routine> GetRoutinesByUser(int userId)
        {
            return repository.GetRoutinesByUser(userId);
        }

        public Routine? GetRoutineById(int routineId)
        {
            return repository.GetRoutineById(routineId);
        }

        // Registro original.
        public bool RegisterRoutine(
            int userId,
            string name,
            string description,
            int duration,
            DateTime startDate,
            DateTime endDate)
        {
            return RegisterRoutine(
                userId,
                name,
                description,
                duration,
                startDate,
                endDate,
                0,
                0
            );
        }

        // Registro con series y repeticiones.
        public bool RegisterRoutine(
            int userId,
            string name,
            string description,
            int duration,
            DateTime startDate,
            DateTime endDate,
            int sets,
            int repetitions)
        {
            if (userId <= 0 ||
                !IsValidRoutine(
                    name,
                    duration,
                    startDate,
                    endDate) ||
                !IsValidExercise(sets, repetitions))
            {
                return false;
            }

            User? user =
                userRepository.GetUserById(userId);

            if (user == null)
            {
                return false;
            }

            Routine routine = new Routine(
                0,
                name.Trim(),
                description?.Trim() ?? string.Empty,
                duration,
                startDate,
                endDate,
                0,
                sets,
                repetitions
            );

            return repository.AddRoutine(
                userId,
                routine
            );
        }

        // Edicion original.
        public bool UpdateRoutine(
            int routineId,
            string name,
            string description,
            int duration,
            DateTime startDate,
            DateTime endDate)
        {
            if (!IsValidRoutine(
                name,
                duration,
                startDate,
                endDate))
            {
                return false;
            }

            Routine? routine =
                repository.GetRoutineById(routineId);

            if (routine == null)
            {
                return false;
            }

            UpdateRoutineInformation(
                routine,
                name,
                description,
                duration,
                startDate,
                endDate
            );

            return repository.UpdateRoutine(routine);
        }

        // Edicion con series y repeticiones.
        public bool UpdateRoutine(
            int routineId,
            string name,
            string description,
            int duration,
            DateTime startDate,
            DateTime endDate,
            int sets,
            int repetitions)
        {
            if (!IsValidRoutine(
                name,
                duration,
                startDate,
                endDate) ||
                !IsValidExercise(sets, repetitions))
            {
                return false;
            }

            Routine? routine =
                repository.GetRoutineById(routineId);

            if (routine == null)
            {
                return false;
            }

            UpdateRoutineInformation(
                routine,
                name,
                description,
                duration,
                startDate,
                endDate
            );

            routine.Sets = sets;
            routine.Repetitions = repetitions;

            return repository.UpdateRoutine(routine);
        }

        public bool DeleteRoutine(int routineId)
        {
            if (routineId <= 0)
            {
                return false;
            }

            return repository.DeleteRoutine(routineId);
        }

        public bool AssignTrainerToRoutine(
            int routineId,
            int trainerId)
        {
            if (routineId <= 0 || trainerId <= 0)
            {
                return false;
            }

            return repository.AssignTrainerToRoutine(
                routineId,
                trainerId
            );
        }

        public List<Routine> GetRoutinesByTrainer(
            int trainerId)
        {
            if (trainerId <= 0)
            {
                return new List<Routine>();
            }

            return repository
                .GetRoutinesByTrainer(trainerId)
                .OrderBy(routine => routine.EndDate)
                .ToList();
        }

        public List<Routine> GetExpiringRoutinesByTrainer(
            int trainerId,
            int daysBeforeExpiration = 7)
        {
            if (trainerId <= 0 ||
                daysBeforeExpiration < 0)
            {
                return new List<Routine>();
            }

            DateTime today = DateTime.Today;

            DateTime limitDate =
                today.AddDays(daysBeforeExpiration);

            return GetRoutinesByTrainer(trainerId)
                .Where(routine =>
                    routine.EndDate.Date >= today &&
                    routine.EndDate.Date <= limitDate)
                .OrderBy(routine => routine.EndDate)
                .ToList();
        }

        // Validaciones generales de la rutina.
        private static bool IsValidRoutine(
            string name,
            int duration,
            DateTime startDate,
            DateTime endDate)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   duration > 0 &&
                   endDate.Date >= startDate.Date;
        }

        // Validaciones de series y repeticiones.
        private static bool IsValidExercise(
            int sets,
            int repetitions)
        {
            return sets >= 0 &&
                   repetitions >= 0 &&
                   (
                       (sets == 0 && repetitions == 0) ||
                       (sets > 0 && repetitions > 0)
                   );
        }

        // Actualizar informacion general.
        private static void UpdateRoutineInformation(
            Routine routine,
            string name,
            string description,
            int duration,
            DateTime startDate,
            DateTime endDate)
        {
            routine.Name = name.Trim();

            routine.Description =
                description?.Trim() ?? string.Empty;

            routine.Duration = duration;

            routine.StartDate = startDate;

            routine.EndDate = endDate;
        }
    }
}