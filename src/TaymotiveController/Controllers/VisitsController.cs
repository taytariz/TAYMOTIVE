using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveController.Data;
using TaymotiveModels.Models;

namespace TaymotiveController.Controllers
{
    public class VisitsController
    {
        private readonly IVisitRepository repository;

        // Constructor para MySQL.
        public VisitsController()
            : this(new VisitRepository())
        {
        }

        // Compatibilidad temporal con Windows Forms.
        public VisitsController(string filePath)
            : this(new FileVisitRepository(filePath))
        {
        }

        // Inyeccion de dependencias.
        public VisitsController(
            IVisitRepository repository)
        {
            this.repository = repository
                ?? throw new ArgumentNullException(
                    nameof(repository));
        }

        public List<Visit> GetVisits()
        {
            return repository.GetVisits();
        }

        public Visit? GetVisitById(int id)
        {
            return repository.GetVisitById(id);
        }

        public List<Visit> GetVisitsByUser(int userId)
        {
            if (userId <= 0)
            {
                return new List<Visit>();
            }

            return repository
                .GetVisitsByUser(userId)
                .OrderByDescending(v => v.VisitDate)
                .ToList();
        }

        public int CountVisitsByUser(int userId)
        {
            if (userId <= 0)
            {
                return 0;
            }

            return repository
                .GetVisitsByUser(userId)
                .Count;
        }

        public int CountVisitsByDateRange(
            int userId,
            DateTime startDate,
            DateTime endDate)
        {
            if (userId <= 0 ||
                startDate.Date > endDate.Date)
            {
                return 0;
            }

            return repository
                .GetVisitsByUser(userId)
                .Count(v =>
                    v.VisitDate.Date >= startDate.Date &&
                    v.VisitDate.Date <= endDate.Date);
        }

        public bool RegisterVisit(
            int userId,
            DateTime visitDate,
            string className)
        {
            if (!IsValidVisit(userId, className))
            {
                return false;
            }

            List<Visit> visits =
                repository.GetVisitsByUser(userId);

            if (VisitExists(
                visits,
                userId,
                visitDate,
                className))
            {
                return false;
            }

            Visit visit = new Visit(
                0,
                userId,
                visitDate,
                className.Trim()
            );

            return repository.AddVisit(visit);
        }

        public bool UpdateVisit(
            int id,
            int userId,
            DateTime visitDate,
            string className)
        {
            if (id <= 0 ||
                !IsValidVisit(userId, className))
            {
                return false;
            }

            Visit? visit =
                repository.GetVisitById(id);

            if (visit == null)
            {
                return false;
            }

            List<Visit> visits =
                repository.GetVisitsByUser(userId);

            if (VisitExists(
                visits,
                userId,
                visitDate,
                className,
                id))
            {
                return false;
            }

            visit.UserId = userId;

            visit.VisitDate = visitDate;

            visit.ClassName = className.Trim();

            return repository.UpdateVisit(visit);
        }

        public bool DeleteVisit(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            return repository.DeleteVisit(id);
        }

        private static bool IsValidVisit(
            int userId,
            string className)
        {
            return userId > 0 &&
                   !string.IsNullOrWhiteSpace(className) &&
                   className.Trim().Length <= 100;
        }

        private static bool VisitExists(
            List<Visit> visits,
            int userId,
            DateTime visitDate,
            string className,
            int excludedId = 0)
        {
            return visits.Any(v =>
                v.Id != excludedId &&
                v.UserId == userId &&
                v.VisitDate.Date == visitDate.Date &&
                string.Equals(
                    v.ClassName?.Trim(),
                    className.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }
    }
}