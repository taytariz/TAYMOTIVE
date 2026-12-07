using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IBadgeRepository
    {
        List<Badge> GetBadges();

        List<Badge> GetBadgesByUser(int userId);

        Badge? GetBadgeById(int id);

        bool HasBadge(int userId, string badgeName);

        bool AddBadge(Badge badge);

        bool DeleteBadge(int id);
    }
}
