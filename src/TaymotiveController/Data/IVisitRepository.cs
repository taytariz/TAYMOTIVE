using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IVisitRepository
    {
        List<Visit> GetVisits();

        List<Visit> GetVisitsByUser(int userId);

        Visit? GetVisitById(int id);

        bool AddVisit(Visit visit);

        bool UpdateVisit(Visit visit);

        bool DeleteVisit(int id);
    }
}
