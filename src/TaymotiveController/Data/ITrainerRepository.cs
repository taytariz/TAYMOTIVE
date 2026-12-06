using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface ITrainerRepository
    {
        List<Trainer> GetTrainers();

        Trainer? GetTrainerById(int id);

        bool AddTrainer(Trainer trainer);

        bool UpdateTrainer(Trainer trainer);

        bool DeleteTrainer(int id);
    }
}