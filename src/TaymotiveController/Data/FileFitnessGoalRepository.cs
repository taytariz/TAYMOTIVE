using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileFitnessGoalRepository
        : IFitnessGoalRepository
    {
        private readonly FileHandler<FitnessGoal> fileHandler;

        public FileFitnessGoalRepository(string filePath)
        {
            fileHandler =
                new FileHandler<FitnessGoal>(filePath);
        }

        public List<FitnessGoal> GetGoals()
        {
            return fileHandler.Read();
        }

        public List<FitnessGoal> GetGoalsByUser(int userId)
        {
            return GetGoals()
                .Where(g => g.UserId == userId)
                .OrderBy(g => g.EndDate)
                .ToList();
        }

        public FitnessGoal? GetGoalById(int id)
        {
            return GetGoals()
                .FirstOrDefault(g => g.Id == id);
        }

        public bool AddGoal(FitnessGoal goal)
        {
            List<FitnessGoal> goals = GetGoals();

            goal.Id = goals
                .Select(g => g.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            goals.Add(goal);

            fileHandler.Save(goals);

            return true;
        }

        public bool UpdateGoal(FitnessGoal goal)
        {
            List<FitnessGoal> goals = GetGoals();

            int index = goals.FindIndex(
                g => g.Id == goal.Id);

            if (index < 0)
            {
                return false;
            }

            goals[index] = goal;

            fileHandler.Save(goals);

            return true;
        }

        public bool DeleteGoal(int id)
        {
            List<FitnessGoal> goals = GetGoals();

            FitnessGoal? goal =
                goals.FirstOrDefault(g => g.Id == id);

            if (goal == null)
            {
                return false;
            }

            goals.Remove(goal);

            fileHandler.Save(goals);

            return true;
        }
    }
}