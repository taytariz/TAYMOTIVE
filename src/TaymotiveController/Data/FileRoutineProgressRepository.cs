using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileRoutineProgressRepository
        : IRoutineProgressRepository
    {
        private readonly FileHandler<RoutineProgress> fileHandler;

        public FileRoutineProgressRepository(
            string filePath)
        {
            fileHandler =
                new FileHandler<RoutineProgress>(filePath);
        }

        public List<RoutineProgress> GetProgress()
        {
            return fileHandler.Read();
        }

        public List<RoutineProgress> GetProgressByUser(
            int userId)
        {
            return GetProgress()
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.ProgressDate)
                .ThenByDescending(p => p.Id)
                .ToList();
        }

        public List<RoutineProgress> GetProgressByRoutine(
            int userId,
            int routineId)
        {
            return GetProgress()
                .Where(p =>
                    p.UserId == userId &&
                    p.RoutineId == routineId)
                .OrderBy(p => p.ProgressDate)
                .ThenBy(p => p.Id)
                .ToList();
        }

        public bool AddProgress(RoutineProgress progress)
        {
            List<RoutineProgress> records =
                GetProgress();

            progress.Id = records
                .Select(p => p.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            records.Add(progress);

            fileHandler.Save(records);

            return true;
        }

        public bool DeleteProgress(
            int progressId,
            int userId)
        {
            List<RoutineProgress> records =
                GetProgress();

            RoutineProgress? progress =
                records.FirstOrDefault(p =>
                    p.Id == progressId &&
                    p.UserId == userId);

            if (progress == null)
            {
                return false;
            }

            records.Remove(progress);

            fileHandler.Save(records);

            return true;
        }
    }
}