using System;
using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileBadgeRepository : IBadgeRepository
    {
        private readonly FileHandler<Badge> fileHandler;

        public FileBadgeRepository(string filePath)
        {
            fileHandler = new FileHandler<Badge>(filePath);
        }

        public List<Badge> GetBadges()
        {
            return fileHandler.Read();
        }

        public List<Badge> GetBadgesByUser(int userId)
        {
            return GetBadges()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.AwardedDate)
                .ThenByDescending(b => b.Id)
                .ToList();
        }

        public Badge? GetBadgeById(int id)
        {
            return GetBadges()
                .FirstOrDefault(b => b.Id == id);
        }

        public bool HasBadge(int userId, string badgeName)
        {
            return GetBadges().Any(b =>
                b.UserId == userId &&
                string.Equals(
                    b.Name,
                    badgeName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool AddBadge(Badge badge)
        {
            List<Badge> badges = GetBadges();

            bool alreadyExists = badges.Any(b =>
                b.UserId == badge.UserId &&
                string.Equals(
                    b.Name,
                    badge.Name,
                    StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
            {
                return false;
            }

            badge.Id = badges
                .Select(b => b.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            badges.Add(badge);

            fileHandler.Save(badges);

            return true;
        }

        public bool DeleteBadge(int id)
        {
            List<Badge> badges = GetBadges();

            Badge? badge =
                badges.FirstOrDefault(b => b.Id == id);

            if (badge == null)
            {
                return false;
            }

            badges.Remove(badge);

            fileHandler.Save(badges);

            return true;
        }
    }
}