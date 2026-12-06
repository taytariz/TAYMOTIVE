using System.Collections.Generic;
using System.Linq;
using TaymotiveModels.Models;

namespace TaymotiveController.Data
{
    public class FileMeasurementRepository
        : IMeasurementRepository
    {
        private readonly FileHandler<Measurement> fileHandler;

        public FileMeasurementRepository(string filePath)
        {
            fileHandler =
                new FileHandler<Measurement>(filePath);
        }

        public List<Measurement> GetMeasurements()
        {
            return fileHandler.Read();
        }

        public List<Measurement> GetMeasurementsByUser(
            int userId)
        {
            return GetMeasurements()
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.MeasurementDate)
                .ToList();
        }

        public Measurement? GetMeasurementById(int id)
        {
            return GetMeasurements()
                .FirstOrDefault(m => m.Id == id);
        }

        public bool AddMeasurement(
            Measurement measurement)
        {
            List<Measurement> measurements =
                GetMeasurements();

            measurement.Id = measurements
                .Select(m => m.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            measurements.Add(measurement);

            fileHandler.Save(measurements);

            return true;
        }

        public bool UpdateMeasurement(
            Measurement measurement)
        {
            List<Measurement> measurements =
                GetMeasurements();

            Measurement? existingMeasurement =
                measurements.FirstOrDefault(
                    m => m.Id == measurement.Id);

            if (existingMeasurement == null)
            {
                return false;
            }

            existingMeasurement.UserId =
                measurement.UserId;

            existingMeasurement.MeasurementDate =
                measurement.MeasurementDate;

            existingMeasurement.Weight =
                measurement.Weight;

            existingMeasurement.Height =
                measurement.Height;

            existingMeasurement.BMI =
                measurement.BMI;

            fileHandler.Save(measurements);

            return true;
        }

        public bool DeleteMeasurement(int id)
        {
            List<Measurement> measurements =
                GetMeasurements();

            Measurement? measurement =
                measurements.FirstOrDefault(
                    m => m.Id == id);

            if (measurement == null)
            {
                return false;
            }

            measurements.Remove(measurement);

            fileHandler.Save(measurements);

            return true;
        }
    }
}
