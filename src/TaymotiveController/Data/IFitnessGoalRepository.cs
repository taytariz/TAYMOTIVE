using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IFitnessGoalRepository
    {
        List<FitnessGoal> GetGoals();

        List<FitnessGoal> GetGoalsByUser(int userId);

        FitnessGoal? GetGoalById(int id);

        bool AddGoal(FitnessGoal goal);

        bool UpdateGoal(FitnessGoal goal);

        bool DeleteGoal(int id);
    }
}