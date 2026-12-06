using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileRoutineRepository : IRoutineRepository
    {
        private readonly FileHandler<User> fileHandler;

        public FileRoutineRepository(string filePath)
        {
            fileHandler = new FileHandler<User>(filePath);
        }

        public List<Routine> GetRoutines()
        {
            return fileHandler.Read()
                .SelectMany(user => user.Routines)
                .ToList();
        }

        public List<Routine> GetRoutinesByUser(int userId)
        {
            User? user = fileHandler.Read()
                .FirstOrDefault(u => u.Id == userId);

            return user?.Routines ?? new List<Routine>();
        }

        public List<Routine> GetRoutinesByTrainer(int trainerId)
        {
            return GetRoutines()
                .Where(routine =>
                    routine.TrainerId == trainerId)
                .OrderBy(routine => routine.EndDate)
                .ToList();
        }

        public Routine? GetRoutineById(int routineId)
        {
            return GetRoutines()
                .FirstOrDefault(routine =>
                    routine.Id == routineId);
        }

        public bool AddRoutine(int userId, Routine routine)
        {
            List<User> users = fileHandler.Read();

            User? user = users.FirstOrDefault(
                u => u.Id == userId
            );

            if (user == null)
            {
                return false;
            }

            routine.Id = users
                .SelectMany(u => u.Routines)
                .Select(r => r.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            user.Routines.Add(routine);

            fileHandler.Save(users);

            return true;
        }

        public bool UpdateRoutine(Routine routine)
        {
            List<User> users = fileHandler.Read();

            Routine? existingRoutine = users
                .SelectMany(user => user.Routines)
                .FirstOrDefault(r =>
                    r.Id == routine.Id);

            if (existingRoutine == null)
            {
                return false;
            }

            existingRoutine.Name = routine.Name;

            existingRoutine.Description =
                routine.Description;

            existingRoutine.Duration =
                routine.Duration;

            existingRoutine.StartDate =
                routine.StartDate;

            existingRoutine.EndDate =
                routine.EndDate;

            existingRoutine.Sets = routine.Sets;

            existingRoutine.Repetitions =
                routine.Repetitions;

            fileHandler.Save(users);

            return true;
        }

        public bool DeleteRoutine(int routineId)
        {
            List<User> users = fileHandler.Read();

            User? user = users.FirstOrDefault(u =>
                u.Routines.Any(r =>
                    r.Id == routineId));

            if (user == null)
            {
                return false;
            }

            Routine? routine = user.Routines
                .FirstOrDefault(r =>
                    r.Id == routineId);

            if (routine == null)
            {
                return false;
            }

            user.Routines.Remove(routine);

            fileHandler.Save(users);

            return true;
        }

        public bool AssignTrainerToRoutine(
            int routineId,
            int trainerId)
        {
            if (routineId <= 0 || trainerId <= 0)
            {
                return false;
            }

            List<User> users = fileHandler.Read();

            Routine? routine = users
                .SelectMany(user => user.Routines)
                .FirstOrDefault(r =>
                    r.Id == routineId);

            if (routine == null)
            {
                return false;
            }

            routine.TrainerId = trainerId;

            fileHandler.Save(users);

            return true;
        }
    }
}