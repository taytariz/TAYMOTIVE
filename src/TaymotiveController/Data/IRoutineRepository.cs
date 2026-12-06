using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IRoutineRepository
    {
        List<Routine> GetRoutines();

        List<Routine> GetRoutinesByUser(int userId);

        List<Routine> GetRoutinesByTrainer(int trainerId);

        Routine? GetRoutineById(int routineId);

        bool AddRoutine(int userId, Routine routine);

        bool UpdateRoutine(Routine routine);

        bool DeleteRoutine(int routineId);

        bool AssignTrainerToRoutine(
            int routineId,
            int trainerId
        );
    }
}
