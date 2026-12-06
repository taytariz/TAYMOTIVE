using System.Collections.Generic;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public interface IMeasurementRepository
    {
        List<Measurement> GetMeasurements();

        List<Measurement> GetMeasurementsByUser(int userId);

        Measurement? GetMeasurementById(int id);

        bool AddMeasurement(Measurement measurement);

        bool UpdateMeasurement(Measurement measurement);

        bool DeleteMeasurement(int id);
    }
}