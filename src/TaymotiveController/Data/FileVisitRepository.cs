using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileVisitRepository : IVisitRepository
    {
        private readonly FileHandler<Visit> fileHandler;

        public FileVisitRepository(string filePath)
        {
            fileHandler =
                new FileHandler<Visit>(filePath);
        }

        public List<Visit> GetVisits()
        {
            return fileHandler.Read();
        }

        public List<Visit> GetVisitsByUser(int userId)
        {
            return GetVisits()
                .Where(v => v.UserId == userId)
                .OrderByDescending(v => v.VisitDate)
                .ToList();
        }

        public Visit? GetVisitById(int id)
        {
            return GetVisits()
                .FirstOrDefault(v => v.Id == id);
        }

        public bool AddVisit(Visit visit)
        {
            List<Visit> visits = GetVisits();

            visit.Id = visits
                .Select(v => v.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            visits.Add(visit);

            fileHandler.Save(visits);

            return true;
        }

        public bool UpdateVisit(Visit visit)
        {
            List<Visit> visits = GetVisits();

            Visit? existingVisit =
                visits.FirstOrDefault(
                    v => v.Id == visit.Id);

            if (existingVisit == null)
            {
                return false;
            }

            existingVisit.UserId = visit.UserId;

            existingVisit.VisitDate = visit.VisitDate;

            existingVisit.ClassName = visit.ClassName;

            fileHandler.Save(visits);

            return true;
        }

        public bool DeleteVisit(int id)
        {
            List<Visit> visits = GetVisits();

            Visit? visit = visits.FirstOrDefault(
                v => v.Id == id);

            if (visit == null)
            {
                return false;
            }

            visits.Remove(visit);

            fileHandler.Save(visits);

            return true;
        }
    }
}