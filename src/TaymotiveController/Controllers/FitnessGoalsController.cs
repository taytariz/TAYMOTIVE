using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class FitnessGoalsController
    {
        private readonly IFitnessGoalRepository repository;

        // Constructor para MySQL.
        public FitnessGoalsController()
            : this(new FitnessGoalRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public FitnessGoalsController(string filePath)
            : this(new FileFitnessGoalRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public FitnessGoalsController(
            IFitnessGoalRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public List<FitnessGoal> GetGoals()
        {
            return repository.GetGoals();
        }

        public List<FitnessGoal> GetGoalsByUser(int userId)
        {
            if (userId <= 0)
            {
                return new List<FitnessGoal>();
            }

            return repository
                .GetGoalsByUser(userId)
                .OrderBy(g => g.EndDate)
                .ToList();
        }

        public FitnessGoal? GetGoalById(int id)
        {
            return repository.GetGoalById(id);
        }

        public bool RegisterGoal(
            int userId,
            string goalType,
            double initialValue,
            double targetValue,
            DateTime startDate,
            DateTime endDate)
        {
            if (!IsValidGoal(
                userId,
                goalType,
                initialValue,
                targetValue,
                startDate,
                endDate))
            {
                return false;
            }

            FitnessGoal goal = new FitnessGoal(
                0,
                userId,
                goalType.Trim(),
                initialValue,
                targetValue,
                startDate,
                endDate
            );

            goal.UpdateProgress(initialValue);

            return repository.AddGoal(goal);
        }

        public bool UpdateGoal(
            int id,
            int userId,
            string goalType,
            double initialValue,
            double targetValue,
            DateTime startDate,
            DateTime endDate)
        {
            if (id <= 0 ||
                !IsValidGoal(
                    userId,
                    goalType,
                    initialValue,
                    targetValue,
                    startDate,
                    endDate))
            {
                return false;
            }

            FitnessGoal? goal =
                repository.GetGoalById(id);

            if (goal == null)
            {
                return false;
            }

            goal.UserId = userId;
            goal.GoalType = goalType.Trim();
            goal.InitialValue = initialValue;
            goal.TargetValue = targetValue;
            goal.StartDate = startDate;
            goal.EndDate = endDate;

            goal.UpdateProgress(goal.CurrentValue);

            return repository.UpdateGoal(goal);
        }

        public bool UpdateGoalProgress(
            int id,
            double currentValue)
        {
            if (id <= 0 ||
                !double.IsFinite(currentValue) ||
                currentValue < 0)
            {
                return false;
            }

            FitnessGoal? goal =
                repository.GetGoalById(id);

            if (goal == null)
            {
                return false;
            }

            goal.UpdateProgress(currentValue);

            return repository.UpdateGoal(goal);
        }

        public double GetGoalProgress(int id)
        {
            FitnessGoal? goal = GetGoalById(id);

            return goal?.CalculateProgress() ?? 0;
        }

        public bool DeleteGoal(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return repository.DeleteGoal(id);
        }

        public void UpdateAllVisitGoals(
            VisitsController visitsController)
        {
            ArgumentNullException.ThrowIfNull(
                visitsController);

            List<FitnessGoal> goals =
                repository.GetGoals();

            List<Visit> visits =
                visitsController.GetVisits();

            foreach (FitnessGoal goal in goals)
            {
                if (!string.Equals(
                    goal.GoalType.Trim(),
                    "Aumentar visitas",
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int totalVisits = visits.Count(visit =>
                    visit.UserId == goal.UserId &&
                    visit.VisitDate.Date >= goal.StartDate.Date &&
                    visit.VisitDate.Date <= goal.EndDate.Date
                );

                goal.UpdateProgress(totalVisits);

                if (!repository.UpdateGoal(goal))
                {
                    throw new InvalidOperationException(
                        $"No se pudo actualizar el objetivo {goal.Id}."
                    );
                }
            }
        }

        private static bool IsValidGoal(
            int userId,
            string goalType,
            double initialValue,
            double targetValue,
            DateTime startDate,
            DateTime endDate)
        {
            return userId > 0 &&
                   !string.IsNullOrWhiteSpace(goalType) &&
                   goalType.Trim().Length <= 100 &&
                   double.IsFinite(initialValue) &&
                   double.IsFinite(targetValue) &&
                   initialValue >= 0 &&
                   targetValue >= 0 &&
                   startDate.Date <= endDate.Date;
        }
    }
}