using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IRoutineProgressRepository
    {
        List<RoutineProgress> GetProgress();

        List<RoutineProgress> GetProgressByUser(
            int userId);

        List<RoutineProgress> GetProgressByRoutine(
            int userId,
            int routineId);

        bool AddProgress(RoutineProgress progress);

        bool DeleteProgress(
            int progressId,
            int userId);
    }
}