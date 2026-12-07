using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class RoutineProgressController
    {
        private readonly IRoutineProgressRepository repository;

        // Constructor para MySQL.
        public RoutineProgressController()
            : this(new RoutineProgressRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public RoutineProgressController(string filePath)
            : this(new FileRoutineProgressRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public RoutineProgressController(
            IRoutineProgressRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public List<RoutineProgress> GetProgress()
        {
            return repository.GetProgress();
        }

        public List<RoutineProgress> GetProgressByUser(
            int userId)
        {
            if (userId <= 0)
            {
                return new List<RoutineProgress>();
            }

            return repository
                .GetProgressByUser(userId)
                .OrderByDescending(p => p.ProgressDate)
                .ThenByDescending(p => p.Id)
                .ToList();
        }

        public List<RoutineProgress> GetProgressByRoutine(
            int userId,
            int routineId)
        {
            if (userId <= 0 || routineId <= 0)
            {
                return new List<RoutineProgress>();
            }

            return repository
                .GetProgressByRoutine(userId, routineId)
                .OrderBy(p => p.ProgressDate)
                .ThenBy(p => p.Id)
                .ToList();
        }

        public void AddProgress(RoutineProgress progress)
        {
            ArgumentNullException.ThrowIfNull(progress);

            if (progress.UserId <= 0)
            {
                throw new ArgumentException(
                    "Debe seleccionar un usuario válido.");
            }

            if (progress.RoutineId <= 0)
            {
                throw new ArgumentException(
                    "Debe seleccionar una rutina válida.");
            }

            if (string.IsNullOrWhiteSpace(
                progress.ExerciseName))
            {
                throw new ArgumentException(
                    "Debe indicar el nombre del ejercicio.");
            }

            if (progress.ExerciseName.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "El nombre del ejercicio no puede " +
                    "superar los 150 caracteres.");
            }

            if (!double.IsFinite(progress.Weight) ||
                progress.Weight < 0)
            {
                throw new ArgumentException(
                    "El peso debe ser un número válido " +
                    "mayor o igual a cero.");
            }

            if (progress.ProgressDate == default ||
                progress.ProgressDate.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Debe indicar una fecha válida " +
                    "que no sea futura.");
            }

            progress.ExerciseName =
                progress.ExerciseName.Trim();

            if (!repository.AddProgress(progress))
            {
                throw new InvalidOperationException(
                    "No se pudo registrar el progreso. " +
                    "Verifique el usuario y la rutina.");
            }
        }

        public bool DeleteProgress(
            int progressId,
            int userId)
        {
            if (progressId <= 0 || userId <= 0)
            {
                return false;
            }

            return repository.DeleteProgress(
                progressId,
                userId);
        }
    }
}